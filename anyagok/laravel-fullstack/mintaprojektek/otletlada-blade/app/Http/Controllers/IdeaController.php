<?php

namespace App\Http\Controllers;

use App\Models\Idea;

class IdeaController extends Controller
{
    // GET /ideas – az ötletek listája, a legnépszerűbb elöl
    public function index()
    {
        $ideas = Idea::with(['category', 'user'])
            ->withCount(['voters', 'comments'])
            ->orderByDesc('voters_count')
            ->get();

        return view('ideas.index', ['ideas' => $ideas]);
    }

    // GET /ideas/{idea} – egy ötlet a hozzászólásaival
    public function show(Idea $idea)
    {
        $idea->load(['category', 'user', 'comments.user'])
            ->loadCount('voters');

        return view('ideas.show', ['idea' => $idea]);
    }
}
