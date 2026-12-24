<?php

use App\Http\Controllers\Api\IdeaController;
use Illuminate\Support\Facades\Route;

// Nyilvános végpontok
// names(): különben ugyanaz lenne a nevük, mint a webes ideas.index és ideas.show útvonalaknak
Route::apiResource('ideas', IdeaController::class)->only(['index', 'show'])->names('api.ideas');

// Csak érvényes tokennel
Route::middleware('auth:sanctum')->group(function () {
    Route::post('ideas/{idea}/vote', [IdeaController::class, 'vote']);
});
