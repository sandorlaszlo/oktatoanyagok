<?php

use App\Http\Controllers\AuthController;
use App\Http\Controllers\CategoryController;
use App\Http\Controllers\NoteController;
use App\Http\Controllers\NoteQueryBuilderController;
use App\Http\Controllers\StatsController;
use App\Http\Controllers\TagController;
use Illuminate\Support\Facades\Route;

// Nyilvános végpontok
Route::post('register', [AuthController::class, 'register']);
Route::post('login', [AuthController::class, 'login']);
Route::apiResource('categories', CategoryController::class)->only(['index', 'show']);
Route::apiResource('tags', TagController::class)->only(['index']);

// 7. rész: csak érvényes tokennel, különben 401
Route::middleware('auth:sanctum')->group(function () {
    Route::post('logout', [AuthController::class, 'logout']);
    Route::get('user', [AuthController::class, 'me']);

    // Kategóriák írása: csak az admin (CategoryPolicy)
    Route::apiResource('categories', CategoryController::class)->only(['store', 'update', 'destroy']);
    Route::get('categories/{category}/notes', [CategoryController::class, 'notes']);

    // Címkét bármely bejelentkezett felhasználó felvehet
    Route::apiResource('tags', TagController::class)->only(['store']);

    // 5. rész: ugyanaz a lista Query Builderrel, és statisztika (csak admin)
    Route::get('notes-qb', NoteQueryBuilderController::class);
    Route::get('stats', StatsController::class);

    // 6. rész: több jegyzet áthelyezése (csak a saját jegyzetek)
    Route::post('notes/move', [NoteController::class, 'move']);
    Route::apiResource('notes', NoteController::class);
});
