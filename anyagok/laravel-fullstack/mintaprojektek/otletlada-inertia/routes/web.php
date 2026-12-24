<?php

use App\Http\Controllers\AuthController;
use App\Http\Controllers\CommentController;
use App\Http\Controllers\IdeaController;
use App\Http\Controllers\IdeaStatusController;
use App\Http\Controllers\VoteController;
use App\Models\Idea;
use Illuminate\Support\Facades\Route;

Route::redirect('/', '/ideas');

// Egyszerű oldal, amelyhez nem kell controller
Route::inertia('/about', 'About')->name('about');

// Csak vendégeknek: aki már belépett, azt a guest middleware továbbküldi
Route::middleware('guest')->group(function () {
    Route::get('/register', [AuthController::class, 'showRegister'])->name('register');
    Route::post('/register', [AuthController::class, 'register']);
    Route::get('/login', [AuthController::class, 'showLogin'])->name('login');
    Route::post('/login', [AuthController::class, 'login'])->middleware('throttle:5,1');
});

// Csak belépve
Route::middleware('auth')->group(function () {
    Route::post('/logout', [AuthController::class, 'logout'])->name('logout');

    // A create és a similar a részletek ELŐTT: különben az /ideas/create-et a {idea} kapná el
    Route::get('/ideas/similar', [IdeaController::class, 'similar'])->name('ideas.similar');
    Route::resource('ideas', IdeaController::class)->except(['index', 'show']);

    Route::post('/ideas/{idea}/vote', [VoteController::class, 'toggle'])->name('ideas.vote');
    Route::post('/ideas/{idea}/comments', [CommentController::class, 'store'])->name('ideas.comments.store');
    Route::get('/board', [IdeaStatusController::class, 'index'])->name('board')->can('moderate', Idea::class);
    Route::patch('/ideas/{idea}/status', [IdeaStatusController::class, 'update'])
        ->name('ideas.status')->can('changeStatus', 'idea');
});

Route::resource('ideas', IdeaController::class)->only(['index', 'show']);
