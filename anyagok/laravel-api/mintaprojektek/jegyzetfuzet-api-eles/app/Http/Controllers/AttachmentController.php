<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreAttachmentRequest;
use App\Http\Resources\AttachmentResource;
use App\Models\Attachment;
use App\Models\Note;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Storage;

class AttachmentController extends Controller
{
    // GET /api/notes/{note}/attachments
    public function index(Note $note)
    {
        Gate::authorize('view', $note);

        return AttachmentResource::collection($note->attachments);
    }

    // POST /api/notes/{note}/attachments   (multipart/form-data, mező: file)
    public function store(StoreAttachmentRequest $request, Note $note)
    {
        $file = $request->file('file');

        // Egyedi, véletlen fájlnévvel menti a jegyzet saját mappájába,
        // az alapértelmezett (privát) tárolóra: storage/app/private/attachments/{id}/...
        $path = $file->store("attachments/{$note->id}");

        $attachment = $note->attachments()->create([
            'original_name' => $file->getClientOriginalName(),
            'path' => $path,
            'mime_type' => $file->getMimeType(),
            'size' => $file->getSize(),
        ]);

        return new AttachmentResource($attachment);
    }

    // GET /api/notes/{note}/attachments/{attachment}/download
    public function download(Note $note, Attachment $attachment)
    {
        Gate::authorize('view', $note);

        // Az eredeti néven tölti le, a böngésző "mentés másként" ablakot nyit
        return Storage::download($attachment->path, $attachment->original_name);
    }

    // DELETE /api/notes/{note}/attachments/{attachment}
    public function destroy(Note $note, Attachment $attachment)
    {
        Gate::authorize('update', $note);

        Storage::delete($attachment->path);
        $attachment->delete();

        return response()->noContent();
    }
}
