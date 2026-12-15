<?php

use App\Http\Middleware\AssignRequestId;
use App\Http\Middleware\DeprecatedVersion;
use App\Http\Middleware\SecurityHeaders;
use Illuminate\Auth\AuthenticationException;
use Illuminate\Foundation\Application;
use Illuminate\Foundation\Configuration\Exceptions;
use Illuminate\Foundation\Configuration\Middleware;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;
use Laravel\Sanctum\Http\Middleware\CheckAbilities;
use Laravel\Sanctum\Http\Middleware\CheckForAnyAbility;
use Symfony\Component\HttpKernel\Exception\AccessDeniedHttpException;
use Symfony\Component\HttpKernel\Exception\NotFoundHttpException;

return Application::configure(basePath: dirname(__DIR__))
    ->withRouting(
        web: __DIR__.'/../routes/web.php',
        api: __DIR__.'/../routes/api.php',
        // 12. rész: a meglévő végpontok az 1. verzió: /api/v1/...
        apiPrefix: 'api/v1',
        commands: __DIR__.'/../routes/console.php',
        health: '/up',
        // A 2. verzió külön útvonalfájlban: /api/v2/...
        then: function () {
            Route::middleware('api')
                ->prefix('api/v2')
                ->name('v2.')
                ->group(base_path('routes/api_v2.php'));
        },
    )
    ->withMiddleware(function (Middleware $middleware): void {
        // 7. rész: az API-n a bejelentkezés nélküli kérés ne irányítódjon át egy /login oldalra
        $middleware->redirectGuestsTo(fn (Request $request) => $request->is('api/*') ? null : '/login');

        // 11. rész: az 'api' korlát minden /api/... útvonalra
        $middleware->throttleApi();

        // Biztonsági fejlécek minden API-válaszra
        $middleware->api(append: [SecurityHeaders::class]);

        // 14. rész: kérésazonosító minden kéréshez (a naplóban és a válaszban)
        $middleware->append(AssignRequestId::class);

        // A Sanctum token-jogosultság (ability) middleware-jei
        $middleware->alias([
            'abilities' => CheckAbilities::class,
            'ability' => CheckForAnyAbility::class,
            // 12. rész: elavult verzió jelzése
            'deprecated' => DeprecatedVersion::class,
        ]);
    })
    ->withExceptions(function (Exceptions $exceptions): void {
        // Az /api/... útvonalakon a hibák is mindig JSON-ként jönnek
        $exceptions->shouldRenderJsonWhen(
            fn (Request $request) => $request->is('api/*') || $request->expectsJson(),
        );

        // 7. rész – 401: nincs token, vagy érvénytelen (a bejelentkezést igénylő végpontokon)
        $exceptions->render(function (AuthenticationException $e, Request $request) {
            if ($request->is('api/*')) {
                return response()->json(['message' => 'Authentication required.'], 401);
            }
        });

        // 7. rész – 403: be van jelentkezve, de a Policy nem engedi a műveletet
        $exceptions->render(function (AccessDeniedHttpException $e, Request $request) {
            if ($request->is('api/*')) {
                return response()->json(['message' => 'You are not allowed to perform this action.'], 403);
            }
        });

        // 404: nem létező azonosító (pl. /api/notes/9999) vagy útvonal, egységes JSON üzenettel
        $exceptions->render(function (NotFoundHttpException $e, Request $request) {
            if ($request->is('api/*')) {
                return response()->json(['message' => 'The requested resource was not found.'], 404);
            }
        });
    })->create();
