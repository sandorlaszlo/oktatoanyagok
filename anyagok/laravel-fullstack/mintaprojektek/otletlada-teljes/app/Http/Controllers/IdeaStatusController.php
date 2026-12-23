<?php

namespace App\Http\Controllers;

use App\Enums\IdeaStatus;
use App\Models\Idea;
use Illuminate\Http\Request;
use Illuminate\Validation\Rule;

class IdeaStatusController extends Controller
{
    // PATCH /ideas/{idea}/status – csak admin (a jogosultságot az útvonal ellenőrzi)
    public function update(Request $request, Idea $idea)
    {
        $validated = $request->validate([
            'status' => ['required', Rule::enum(IdeaStatus::class)],
        ]);

        // A status nincs a kitölthető mezők között, ezért külön állítjuk be
        $idea->status = $validated['status'];
        $idea->save();

        return back()->with('success', 'Új állapot: '.$idea->status->label().'.');
    }
}
