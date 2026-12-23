<?php

namespace App\Providers;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\ServiceProvider;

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
    }
}
