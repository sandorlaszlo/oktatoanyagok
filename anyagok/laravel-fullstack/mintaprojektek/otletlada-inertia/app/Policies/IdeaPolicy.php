<?php

namespace App\Policies;

use App\Enums\IdeaStatus;
use App\Models\Idea;
use App\Models\User;

class IdeaPolicy
{
    // Módosítani csak a beküldő tud, és csak addig, amíg az ötlettel nem kezdtek foglalkozni
    public function update(User $user, Idea $idea): bool
    {
        return $idea->user_id === $user->id && $idea->status === IdeaStatus::New;
    }

    // Törölni a beküldő és az admin tud
    public function delete(User $user, Idea $idea): bool
    {
        return $idea->user_id === $user->id || $user->is_admin;
    }

    // 15. rész: az állapottáblát csak admin látja
    public function moderate(User $user): bool
    {
        return $user->is_admin;
    }

    // Az állapotot csak admin állíthatja
    public function changeStatus(User $user, Idea $idea): bool
    {
        return $user->is_admin;
    }
}
