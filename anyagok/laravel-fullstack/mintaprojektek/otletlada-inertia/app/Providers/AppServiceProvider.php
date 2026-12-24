<?php

namespace App\Providers;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Support\ServiceProvider;
use Inertia\ExceptionResponse;
use Inertia\Inertia;

class AppServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        //
    }

    public function boot(): void
    {
        // Fejlesztés közben kivételt kapunk, ha egy kapcsolat előtöltés nélkül töltődne be (N+1).
        // Lásd: Laravel REST API sorozat, 13. rész, 4. szakasz.
        Model::preventLazyLoading(! $this->app->isProduction());

        // 11. rész: az oldalak közvetlenül a tömböt vagy az objektumot kapják, "data" burkolat nélkül
        JsonResource::withoutWrapping();

        // 13. rész: a hibák is Vue-oldalon jelenjenek meg
        Inertia::handleExceptionsUsing(function (ExceptionResponse $response) {
            // Lejárt CSRF-token: marad az oldal, és kap egy üzenetet
            if ($response->statusCode() === 419) {
                return Inertia::flash('error', 'Az oldal lejárt, próbáld újra!')->back();
            }

            // Szerverhibánál fejlesztés közben a részletes hibaoldalra van szükség
            $statuses = config('app.debug') ? [403, 404] : [403, 404, 500, 503];

            // Aki JSON-t vár (17. rész), az a hibát is JSON-ban kapja
            $wantsJson = $response->request->is('api/*') || $response->request->expectsJson();

            if (! $wantsJson && in_array($response->statusCode(), $statuses)) {
                return $response->render('ErrorPage', ['status' => $response->statusCode()])->withSharedData();
            }
        });
    }
}
