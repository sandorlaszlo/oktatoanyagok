<?php

namespace App\Http\Controllers\V2;

use App\Http\Controllers\Controller;
use App\Http\Resources\V2\NoteResource;
use App\Models\Note;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;

class NoteController extends Controller
{
    public function index(Request $request)
    {
        $notes = $request->user()->notes()->with('category')->latest()->paginate();

        return NoteResource::collection($notes);
    }

    public function show(Note $note)
    {
        Gate::authorize('view', $note);

        return new NoteResource($note->load('category'));
    }
}
