<?php

use App\Http\Controllers\AuthController;
use App\Http\Controllers\GameController;
use Illuminate\Support\Facades\Route;

// Nyilvános: bejelentkezés és a játékok olvasása
Route::post('login', [AuthController::class, 'login']);
Route::apiResource('games', GameController::class)->only(['index', 'show']);

// Csak érvényes tokennel (Authorization: Bearer …), különben 401
Route::middleware('auth:sanctum')->group(function () {
    Route::post('logout', [AuthController::class, 'logout']);
    Route::get('user', [AuthController::class, 'me']);

    // Felvétel, módosítás, törlés (a törlést a GamePolicy csak az adminnak engedi)
    Route::apiResource('games', GameController::class)->only(['store', 'update', 'destroy']);
});
