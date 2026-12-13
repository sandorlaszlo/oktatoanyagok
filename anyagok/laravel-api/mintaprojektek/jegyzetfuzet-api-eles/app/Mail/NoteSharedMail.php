<?php

namespace App\Mail;

use App\Models\Note;
use App\Models\User;
use Illuminate\Bus\Queueable;
use Illuminate\Mail\Mailable;
use Illuminate\Mail\Mailables\Content;
use Illuminate\Mail\Mailables\Envelope;
use Illuminate\Queue\SerializesModels;

class NoteSharedMail extends Mailable
{
    use Queueable, SerializesModels;

    // A public tulajdonságok automatikusan elérhetők a nézetben
    public function __construct(
        public Note $note,
        public User $sharedBy,
    ) {}

    public function envelope(): Envelope
    {
        $name = $this->sharedBy->name;

        return new Envelope(subject: "{$name} shared a note with you");
    }

    public function content(): Content
    {
        return new Content(markdown: 'mail.note-shared');
    }
}
