<?php

namespace App\Http\Controllers;

use App\Http\Resources\NoteResource;
use App\Models\Category;
use App\Models\Note;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\ValidationException;

// 13. rész: a kukába tett (soft delete-tel törölt) jegyzetek
class TrashController extends Controller
{
    // GET /api/trash
    public function index(Request $request)
    {
        $notes = $request->user()->notes()->onlyTrashed()
            ->with(['category', 'tags'])
            ->latest('deleted_at')
            ->paginate();

        return NoteResource::collection($notes);
    }

    // POST /api/trash/{note}/restore
    public function restore(Note $note)
    {
        Gate::authorize('restore', $note);

        // A 6. rész szabálya itt is él: a kukás jegyzet nem foglal helyet,
        // ezért visszaállításkor újra ellenőrizni kell, elfér-e a kategóriájában
        $category = Category::find($note->category_id);
        $free = $category->max_notes - $category->notes()->count();

        if ($free < 1) {
            throw ValidationException::withMessages([
                'category_id' => "The category is full (free places: {$free}).",
            ]);
        }

        $note->restore();

        return new NoteResource($note->load(['category', 'tags']));
    }

    // DELETE /api/trash/{note}  – végleges törlés (fájlokkal együtt)
    public function destroy(Note $note)
    {
        Gate::authorize('forceDelete', $note);

        $note->forceDelete();

        return response()->noContent();
    }
}
