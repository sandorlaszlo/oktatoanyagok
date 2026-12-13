<?php

use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Route;

test('health: minden rendben', function () {
    $r = $this->getJson('/api/health');
    $r->assertOk()->assertJsonPath('status', 'ok');
    $this->get('/up')->assertOk();
});

test('kérésazonosító a válaszban és a naplóban', function () {
    $r = $this->getJson('/api/categories');
    $id = $r->headers->get('X-Request-Id');
    expect($id)->toBeString();

    // A naplósorban is megjelenik
    Route::get('/api/log-demo', function () {
        Log::info('Export started', ['user_id' => 5]);

        return response()->noContent();
    });
    $r = $this->get('/api/log-demo');
    $lines = file(storage_path('logs/laravel.log'));
    $last = trim(end($lines));
    expect($last)->toContain($r->headers->get('X-Request-Id'));
});

test('karbantartási mód', function () {
    Artisan::call('down', ['--secret' => 'letmein123', '--retry' => 60]);
    try {
        $r = $this->getJson('/api/categories');
        $b = $this->get('/letmein123');
        $cookie = collect($b->headers->getCookies())->first();
        $ok = $this->withCredentials()->withUnencryptedCookie('laravel_maintenance', $cookie->getValue())->getJson('/api/categories');
        $ok->assertOk();
        $r->assertStatus(503);
    } finally {
        Artisan::call('up');
    }
});
