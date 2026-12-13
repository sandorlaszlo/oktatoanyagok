<?php

namespace App\Http\Controllers;

use App\Events\NoteShared;
use App\Http\Requests\ShareNoteRequest;
use App\Models\Note;

class ShareNoteController extends Controller
{
    // POST /api/notes/{note}/share   {"email": "..."}
    public function __invoke(ShareNoteRequest $request, Note $note)
    {
        // Csak jelezzük, hogy megtörtént; a levélküldés a háttérben fut
        NoteShared::dispatch($note, $request->user(), $request->validated('email'));

        // 202 Accepted: a kérést elfogadtuk, de a feldolgozás még nem fejeződött be
        return response()->json(['message' => 'The note will be shared shortly.'], 202);
    }
}
