<?php

namespace App\Http\Controllers;

use App\Enums\IdeaStatus;
use App\Http\Resources\IdeaResource;
use App\Models\Idea;
use Illuminate\Http\Request;
use Illuminate\Validation\Rule;
use Inertia\Inertia;

class IdeaStatusController extends Controller
{
    // GET /board – az összes ötlet állapot szerint (csak admin)
    public function index()
    {
        $ideas = Idea::with(['category', 'user'])
            ->withCount('voters')
            ->orderByDesc('voters_count')
            ->orderBy('id')
            ->get();

        return Inertia::render('Board', [
            'ideas' => IdeaResource::collection($ideas),
        ]);
    }

    // PATCH /ideas/{idea}/status – csak admin (a jogosultságot az útvonal ellenőrzi)
    public function update(Request $request, Idea $idea)
    {
        $validated = $request->validate([
            'status' => ['required', Rule::enum(IdeaStatus::class)],
        ]);

        // A status nincs a kitölthető mezők között, ezért külön állítjuk be
        $idea->status = $validated['status'];
        $idea->save();

        return Inertia::flash('success', "Új állapot: {$idea->status->label()}.")->back();
    }
}
