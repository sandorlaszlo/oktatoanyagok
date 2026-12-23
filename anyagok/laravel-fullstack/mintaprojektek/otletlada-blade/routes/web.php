<?php

use App\Http\Controllers\IdeaController;
use Illuminate\Support\Facades\Route;

// A kezdőlap az ötletek listájára visz
Route::redirect('/', '/ideas');

// Egyszerű oldal, amelyhez nem kell controller
Route::view('/about', 'about')->name('about');

// Egyelőre csak a lista és a részletek; az űrlapok a 4. részben jönnek
Route::resource('ideas', IdeaController::class)->only(['index', 'show']);
