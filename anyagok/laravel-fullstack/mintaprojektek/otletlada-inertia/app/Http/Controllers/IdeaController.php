<?php

namespace App\Http\Controllers;

use App\Actions\SearchIdeas;
use App\Enums\IdeaStatus;
use App\Http\Requests\IdeaRequest;
use App\Http\Resources\IdeaResource;
use App\Models\Category;
use App\Models\Idea;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Inertia\Inertia;

class IdeaController extends Controller
{
    // GET /ideas?q=…&category=…&status=…&sort=…&page=…
    public function index(Request $request, SearchIdeas $search)
    {
        // 14. rész: a függvényként megadott prop csak akkor fut le, ha a kérés tényleg kéri
        return Inertia::render('ideas/Index', [
            'ideas' => fn () => IdeaResource::collection($search->handle($request)),
            'filters' => [
                'q' => $request->string('q')->trim()->value(),
                'category' => $request->integer('category') ?: '',
                'status' => $request->enum('status', IdeaStatus::class)?->value ?? '',
                'sort' => $request->string('sort')->value(),
            ],
            'categories' => fn () => $this->categories(),
            // A böngésző külön kérésben kéri el, amikor az oldal már látszik
            'stats' => Inertia::defer(fn () => $this->stats()),
        ]);
    }

    // GET /ideas/similar?title=… – nem oldal, hanem JSON: a beküldő űrlap kéri gépelés közben
    public function similar(Request $request)
    {
        // Csak a legalább négybetűs szavakat keressük: "Több pad az udvarra" → több, udvarra
        $words = $request->string('title')->squish()->explode(' ')->filter(fn ($word) => mb_strlen($word) >= 4);

        if ($words->isEmpty()) {
            return [];
        }

        return Idea::where(fn ($query) => $words->each(fn ($word) => $query->orWhere('title', 'like', "%{$word}%")))
            ->orderBy('title')
            ->limit(3)
            ->get(['id', 'title']);
    }

    // GET /ideas/create
    public function create()
    {
        return Inertia::render('ideas/Create', [
            'categories' => $this->categories(),
        ]);
    }

    // POST /ideas – hibás adatnál az IdeaRequest visszairányít, a hibák az errors propba kerülnek
    public function store(IdeaRequest $request)
    {
        $idea = new Idea($request->validated());
        $idea->user_id = $request->user()->id; // soha nem az űrlapból!
        $idea->save();

        Inertia::flash('success', 'Az ötletet elmentettük.');

        return redirect()->route('ideas.show', $idea);
    }

    // GET /ideas/{idea}
    public function show(Request $request, Idea $idea)
    {
        $idea->load(['category', 'user', 'comments.user'])
            ->loadCount('voters')
            ->loadExists(Idea::votedBy($request->user()));

        return Inertia::render('ideas/Show', [
            'idea' => new IdeaResource($idea),
        ]);
    }

    // GET /ideas/{idea}/edit
    public function edit(Idea $idea)
    {
        Gate::authorize('update', $idea);

        return Inertia::render('ideas/Edit', [
            'idea' => new IdeaResource($idea->load(['category', 'user'])),
            'categories' => $this->categories(),
        ]);
    }

    // PUT /ideas/{idea}
    public function update(IdeaRequest $request, Idea $idea)
    {
        Gate::authorize('update', $idea);

        $idea->update($request->validated());

        Inertia::flash('success', 'A módosítást elmentettük.');

        return redirect()->route('ideas.show', $idea);
    }

    // DELETE /ideas/{idea}
    public function destroy(Idea $idea)
    {
        Gate::authorize('delete', $idea);

        $idea->delete();

        Inertia::flash('success', 'Az ötletet töröltük.');

        return redirect()->route('ideas.index');
    }

    // Hány ötlet van az egyes állapotokban: ['new' => 3, 'planned' => 2, …]
    private function stats()
    {
        return Idea::toBase()
            ->selectRaw('status, count(*) as total')
            ->groupBy('status')
            ->pluck('total', 'status');
    }

    // Az űrlap legördülő listájához: csak az azonosító és a név
    private function categories()
    {
        return Category::orderBy('name')->get(['id', 'name']);
    }
}
