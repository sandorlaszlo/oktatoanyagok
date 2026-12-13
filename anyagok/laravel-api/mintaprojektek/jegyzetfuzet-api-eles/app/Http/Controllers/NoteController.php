<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreNoteRequest;
use App\Http\Requests\UpdateNoteRequest;
use App\Http\Resources\NoteResource;
use App\Models\Note;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;

class NoteController extends Controller
{
    public function index(Request $request)
    {
        $query = Note::with('category')->latest();
        if (! $request->user()->is_admin) {
            $query->where('user_id', $request->user()->id);
        }

        return NoteResource::collection($query->paginate());
    }

    public function store(StoreNoteRequest $request)
    {
        $data = $request->validated();
        $data['user_id'] = $request->user()->id;
        $note = Note::create($data);

        return new NoteResource($note->load('category'));
    }

    public function show(Note $note)
    {
        Gate::authorize('view', $note);

        return new NoteResource($note->load('category'));
    }

    public function update(UpdateNoteRequest $request, Note $note)
    {
        $note->update($request->validated());

        return new NoteResource($note->load('category'));
    }

    public function destroy(Note $note)
    {
        Gate::authorize('delete', $note);
        $note->delete();

        return response()->noContent();
    }
}
