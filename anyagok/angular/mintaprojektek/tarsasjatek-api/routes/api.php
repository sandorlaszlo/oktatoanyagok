<?php

use App\Http\Controllers\GameController;
use Illuminate\Support\Facades\Route;

// index, show, store, update (PUT és PATCH), destroy
Route::apiResource('games', GameController::class);
