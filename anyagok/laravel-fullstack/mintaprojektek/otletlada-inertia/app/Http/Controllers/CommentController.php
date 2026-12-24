<?php

namespace App\Http\Controllers;

use App\Models\Idea;
use Illuminate\Http\Request;
use Inertia\Inertia;

class CommentController extends Controller
{
    // POST /ideas/{idea}/comments
    public function store(Request $request, Idea $idea)
    {
        $validated = $request->validate([
            'comment' => ['required', 'string', 'min:3', 'max:500'],
        ]);

        $comment = $idea->comments()->make(['body' => $validated['comment']]);
        $comment->user_id = $request->user()->id;
        $comment->save();

        return Inertia::flash('success', 'A hozzászólást elmentettük.')->back();
    }
}
