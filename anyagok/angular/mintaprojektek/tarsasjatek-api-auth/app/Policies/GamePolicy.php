<?php

namespace App\Policies;

use App\Models\Game;
use App\Models\User;

// A GamePolicy a neve alapján magától kapcsolódik a Game modellhez.
class GamePolicy
{
    // Játékot törölni csak az admin tud (különben 403)
    public function delete(User $user, Game $game): bool
    {
        return $user->is_admin;
    }
}
