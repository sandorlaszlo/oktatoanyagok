<?php

namespace App\Providers;

use App\Models\User;
use Illuminate\Auth\Notifications\ResetPassword;
use Illuminate\Cache\RateLimiting\Limit;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Events\QueryExecuted;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\RateLimiter;
use Illuminate\Support\ServiceProvider;

class AppServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        // 7. rész: egyszerű szabály Policy nélkül, ha nem egy modellhez tartozik
        Gate::define('view-stats', fn (User $user) => $user->is_admin);

        // 13. rész: fejlesztéskor és tesztben szigorú Eloquent:
        // - lazy loading (N+1) tiltása,
        // - nem létező / be nem töltött attribútum olvasása hiba,
        // - nem fillable mező tömeges kitöltése hiba (csendes kihagyás helyett)
        Model::shouldBeStrict(! $this->app->isProduction());

        // Élesben tilos a teljes adatbázist törlő parancsok futtatása
        // (migrate:fresh, migrate:refresh, migrate:reset, db:wipe)
        DB::prohibitDestructiveCommands($this->app->isProduction());

        // Lassú lekérdezések naplózása (a határ a config/database.php-ban)
        DB::listen(function (QueryExecuted $query) {
            if ($query->time >= config('database.slow_query_ms')) {
                Log::warning('Slow query', [
                    'sql' => $query->sql,
                    'time_ms' => $query->time,
                ]);
            }
        });

        // Általános korlát az API-ra: percenként 60 kérés felhasználónként
        // (bejelentkezés nélkül IP-címenként)
        RateLimiter::for('api', function (Request $request) {
            return Limit::perMinute(60)->by($request->user()?->id ?: $request->ip());
        });

        // Bejelentkezés: percenként 5 próbálkozás e-mail-cím + IP-cím párosonként
        // (a jelszó végigpróbálgatása ellen)
        RateLimiter::for('login', function (Request $request) {
            return Limit::perMinute(5)
                ->by(strtolower((string) $request->input('email')).'|'.$request->ip())
                ->response(function (Request $request, array $headers) {
                    return response()->json(
                        ['message' => 'Too many login attempts. Please try again later.'],
                        429,
                        $headers,
                    );
                });
        });

        // A jelszó-visszaállító levélben lévő link a frontendre mutasson, ne az API-ra
        ResetPassword::createUrlUsing(function (User $user, string $token) {
            return config('app.frontend_url').'/reset-password?token='.$token
                .'&email='.urlencode($user->email);
        });
    }
}
