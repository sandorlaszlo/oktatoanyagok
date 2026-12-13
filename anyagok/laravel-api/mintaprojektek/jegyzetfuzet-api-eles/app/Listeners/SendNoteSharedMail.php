<?php

namespace App\Listeners;

use App\Events\NoteShared;
use App\Mail\NoteSharedMail;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Support\Facades\Mail;

// ShouldQueue: a listener nem a kérés alatt fut, hanem a háttérben (queue worker)
class SendNoteSharedMail implements ShouldQueue
{
    public function handle(NoteShared $event): void
    {
        Mail::to($event->email)->send(new NoteSharedMail($event->note, $event->sharedBy));
    }
}
