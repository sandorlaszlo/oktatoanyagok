<?php

namespace App\Actions;

use App\Models\Idea;
use App\Models\User;
use Illuminate\Validation\ValidationException;

// Szavazat leadása vagy visszavonása. A szabály itt van, ezért a weben és az API-n is érvényes.
class ToggleVote
{
    public function handle(User $user, Idea $idea): void
    {
        // Közben egy admin lezárhatta az ötletet, amit a felhasználó oldala még nem tud
        if (! $idea->isOpen()) {
            throw ValidationException::withMessages(['vote' => 'Lezárt ötletre már nem lehet szavazni.']);
        }

        $idea->voters()->toggle($user->id);
    }
}
