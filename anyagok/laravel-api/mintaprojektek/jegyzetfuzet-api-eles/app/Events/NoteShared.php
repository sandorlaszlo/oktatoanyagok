<?php

namespace App\Events;

use App\Models\Note;
use App\Models\User;
use Illuminate\Foundation\Events\Dispatchable;
use Illuminate\Queue\SerializesModels;

// Esemény: "egy jegyzetet megosztottak". Csak adatot hordoz, nem csinál semmit.
class NoteShared
{
    use Dispatchable, SerializesModels;

    public function __construct(
        public Note $note,
        public User $sharedBy,
        public string $email,
    ) {}
}
