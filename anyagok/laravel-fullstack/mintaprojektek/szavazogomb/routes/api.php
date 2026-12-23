<?php

use App\Models\Idea;
use Illuminate\Support\Facades\Route;

// 5. REST API: csak JSON-t ad, a felület egy külön projekt (kulon-frontend)
Route::get('ideas', fn () => Idea::all(['id', 'title', 'votes']));
Route::post('ideas/{idea}/vote', function (Idea $idea) {
    $idea->increment('votes');

    return response()->json(['votes' => $idea->votes]);
});
