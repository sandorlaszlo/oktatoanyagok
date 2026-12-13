<?php

namespace App\Http\Controllers;

use App\Http\Resources\NoteResource;
use App\Models\Note;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;

// 13. rész: a kukába tett (soft delete-tel törölt) jegyzetek
class TrashController extends Controller
{
    // GET /api/trash
    public function index(Request $request)
    {
        $notes = $request->user()->notes()->onlyTrashed()
            ->with('category')
            ->latest('deleted_at')
            ->paginate();

        return NoteResource::collection($notes);
    }

    // POST /api/trash/{note}/restore
    public function restore(Note $note)
    {
        Gate::authorize('restore', $note);

        $note->restore();

        return new NoteResource($note->load('category'));
    }

    // DELETE /api/trash/{note}  – végleges törlés (fájlokkal együtt)
    public function destroy(Note $note)
    {
        Gate::authorize('forceDelete', $note);

        $note->forceDelete();

        return response()->noContent();
    }
}
