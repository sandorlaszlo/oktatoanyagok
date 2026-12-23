<?php

namespace App\Http\Controllers;

use App\Enums\IdeaStatus;
use App\Http\Requests\IdeaRequest;
use App\Models\Category;
use App\Models\Idea;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;

class IdeaController extends Controller
{
    // GET /ideas?q=…&category=…&status=…&sort=… – szűrhető, rendezhető, lapozott lista
    public function index(Request $request)
    {
        $ideas = Idea::with(['category', 'user'])
            ->withCount(['voters', 'comments'])
            ->filter(
                $request->string('q')->trim()->value(),
                $request->integer('category'),
                $request->enum('status', IdeaStatus::class), // ismeretlen értéknél null
                $request->input('sort'),
            )
            ->paginate(5)
            ->withQueryString();

        return view('ideas.index', [
            'ideas' => $ideas,
            'categories' => Category::orderBy('name')->get(),
        ]);
    }

    // GET /ideas/create – üres űrlap
    public function create()
    {
        return view('ideas.create', [
            'idea' => new Idea,
            'categories' => Category::orderBy('name')->get(),
        ]);
    }

    // POST /ideas – az új ötlet mentése
    public function store(IdeaRequest $request)
    {
        $idea = new Idea($request->validated());
        $idea->user_id = $request->user()->id; // soha nem az űrlapból!
        $idea->save();

        return redirect()->route('ideas.show', $idea)
            ->with('success', 'Az ötletet elmentettük.');
    }

    // GET /ideas/{idea} – egy ötlet a hozzászólásaival
    public function show(Request $request, Idea $idea)
    {
        $idea->load(['category', 'user', 'comments.user'])
            ->loadCount('voters');

        // Vendégnél a user() null, ilyenkor hamis
        $hasVoted = $request->user() !== null
            && $idea->voters()->whereKey($request->user()->id)->exists();

        return view('ideas.show', ['idea' => $idea, 'hasVoted' => $hasVoted]);
    }

    // GET /ideas/{idea}/edit – űrlap a meglévő adatokkal
    public function edit(Idea $idea)
    {
        Gate::authorize('update', $idea); // tiltásnál 403

        return view('ideas.edit', [
            'idea' => $idea,
            'categories' => Category::orderBy('name')->get(),
        ]);
    }

    // PUT /ideas/{idea} – a módosítás mentése
    public function update(IdeaRequest $request, Idea $idea)
    {
        Gate::authorize('update', $idea);

        $idea->update($request->validated());

        return redirect()->route('ideas.show', $idea)
            ->with('success', 'A módosítást elmentettük.');
    }

    // DELETE /ideas/{idea} – törlés
    public function destroy(Idea $idea)
    {
        Gate::authorize('delete', $idea);

        $idea->delete();

        return redirect()->route('ideas.index')
            ->with('success', 'Az ötletet töröltük.');
    }
}
