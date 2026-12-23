<?php

use App\Http\Controllers\AuthController;
use App\Http\Controllers\CommentController;
use App\Http\Controllers\IdeaController;
use App\Http\Controllers\IdeaStatusController;
use App\Http\Controllers\VoteController;
use Illuminate\Support\Facades\Route;

// A kezdőlap az ötletek listájára visz
Route::redirect('/', '/ideas');

// Egyszerű oldal, amelyhez nem kell controller
Route::view('/about', 'about')->name('about');

// Csak vendégeknek: aki már belépett, azt a guest middleware továbbküldi
Route::middleware('guest')->group(function () {
    Route::get('/register', [AuthController::class, 'showRegister'])->name('register');
    Route::post('/register', [AuthController::class, 'register']);
    Route::get('/login', [AuthController::class, 'showLogin'])->name('login');
    Route::post('/login', [AuthController::class, 'login'])->middleware('throttle:5,1'); // percenként 5 próba
});

// Csak belépve: a vendéget az auth middleware a login nevű útvonalra küldi
Route::middleware('auth')->group(function () {
    Route::post('/logout', [AuthController::class, 'logout'])->name('logout');

    // A create és az edit a lista és a részletek ELŐTT: különben az /ideas/create-et a {idea} kapná el
    Route::resource('ideas', IdeaController::class)->except(['index', 'show']);

    Route::post('/ideas/{idea}/vote', [VoteController::class, 'toggle'])->name('ideas.vote');
    Route::post('/ideas/{idea}/comments', [CommentController::class, 'store'])->name('ideas.comments.store');
    Route::patch('/ideas/{idea}/status', [IdeaStatusController::class, 'update'])
        ->name('ideas.status')->can('changeStatus', 'idea');
});

// Bárki láthatja
Route::view('/live', 'ideas.live')->name('ideas.live'); // 7. rész: ugyanez a lista Livewire-rel
Route::resource('ideas', IdeaController::class)->only(['index', 'show']);
