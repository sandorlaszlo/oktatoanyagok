<?php

namespace App\Http\Controllers\Api;

use App\Actions\SearchIdeas;
use App\Actions\ToggleVote;
use App\Http\Controllers\Controller;
use App\Http\Resources\IdeaResource;
use App\Models\Idea;
use Illuminate\Http\Request;

// 17. rész: ugyanazok az adatok és szabályok, oldal helyett JSON-ban
class IdeaController extends Controller
{
    // GET /api/ideas?q=…&category=…&status=…&sort=…&page=…
    public function index(Request $request, SearchIdeas $search)
    {
        return IdeaResource::collection($search->handle($request));
    }

    // GET /api/ideas/{idea}
    public function show(Request $request, Idea $idea)
    {
        return new IdeaResource($this->details($request, $idea));
    }

    // POST /api/ideas/{idea}/vote
    public function vote(Request $request, Idea $idea, ToggleVote $action)
    {
        $action->handle($request->user(), $idea);

        return new IdeaResource($this->details($request, $idea));
    }

    private function details(Request $request, Idea $idea): Idea
    {
        return $idea->load(['category', 'user', 'comments.user'])
            ->loadCount('voters')
            ->loadExists(Idea::votedBy($request->user()));
    }
}
