<?php

namespace App\Policies;

use App\Models\Note;
use App\Models\User;

class NotePolicy
{
    /**
     * Minden más metódus ELŐTT fut.
     * true: azonnal engedélyez, a többi metódus le sem fut (admin).
     * null: nem dönt, a megfelelő metódus dönt.
     */
    public function before(User $user, string $ability): ?bool
    {
        if ($user->is_admin) {
            return true;
        }

        return null;
    }

    public function view(User $user, Note $note): bool
    {
        return $note->user_id === $user->id;
    }

    public function create(User $user): bool
    {
        return true; // bármely bejelentkezett felhasználó
    }

    public function update(User $user, Note $note): bool
    {
        return $note->user_id === $user->id;
    }

    public function delete(User $user, Note $note): bool
    {
        return $note->user_id === $user->id;
    }

    // 13. rész: visszaállítás és végleges törlés a kukából
    public function restore(User $user, Note $note): bool
    {
        return $note->user_id === $user->id;
    }

    public function forceDelete(User $user, Note $note): bool
    {
        return $note->user_id === $user->id;
    }
}
