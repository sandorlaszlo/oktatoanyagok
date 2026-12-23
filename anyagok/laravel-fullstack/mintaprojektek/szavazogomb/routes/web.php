<?php

use App\Http\Middleware\HandleInertiaRequests;
use App\Models\Idea;
use Illuminate\Support\Facades\Route;
use Inertia\Inertia;

// A rövidség kedvéért a kód itt van, nem controllerekben: így egymás alatt látszik mind az öt megoldás.

Route::view('/', 'home');

// 1. Blade: a gomb egy űrlap, a válasz átirányítás, utána a teljes oldal újra letöltődik
Route::get('/blade', fn () => view('blade', ['ideas' => Idea::all()]));
Route::post('/blade/{idea}/vote', function (Idea $idea) {
    $idea->increment('votes');

    return back();
});

// 2. Blade + Alpine.js: az oldal ugyanúgy Blade, de a gomb fetch-csel küld, és csak egy számot kap vissza
Route::get('/alpine', fn () => view('alpine', ['ideas' => Idea::all()]));
Route::post('/alpine/{idea}/vote', function (Idea $idea) {
    $idea->increment('votes');

    return response()->json(['votes' => $idea->votes]);
});

// 3. Livewire: a gomb komponens, a szavazás a komponens PHP-metódusa (resources/views/livewire/vote-button.blade.php)
Route::get('/livewire', fn () => view('livewire', ['ideas' => Idea::all()]));

// 4. Inertia + Vue: a controller-kód olyan, mint a Blade-nél, de a nézet egy Vue-komponens
Route::middleware(HandleInertiaRequests::class)->group(function () {
    Route::get('/inertia', fn () => Inertia::render('Ideas', ['ideas' => Idea::all(['id', 'title', 'votes'])]));
    Route::post('/inertia/{idea}/vote', function (Idea $idea) {
        $idea->increment('votes');

        return back();
    });
});

// 5. REST API + külön frontend: lásd routes/api.php és a kulon-frontend mappa
