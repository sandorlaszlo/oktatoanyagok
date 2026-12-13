<?php

use App\Http\Controllers\V2\NoteController;
use Illuminate\Support\Facades\Route;

// 2. verzió: /api/v2/...
Route::middleware('auth:sanctum')->group(function () {
    Route::apiResource('notes', NoteController::class)->only(['index', 'show']);
});
