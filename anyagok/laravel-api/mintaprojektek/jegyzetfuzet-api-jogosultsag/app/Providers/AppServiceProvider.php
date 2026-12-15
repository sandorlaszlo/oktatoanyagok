<?php

namespace App\Providers;

use App\Models\User;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;

class AppServiceProvider extends ServiceProvider
{
    /**
     * Register any application services.
     */
    public function register(): void
    {
        //
    }

    /**
     * Bootstrap any application services.
     */
    public function boot(): void
    {
        // 7. rész: egyszerű szabály Policy nélkül, ha nem egy modellhez tartozik.
        // A NotePolicy és a CategoryPolicy nevük alapján, maguktól kapcsolódnak a modellekhez.
        Gate::define('view-stats', fn (User $user) => $user->is_admin);
    }
}
