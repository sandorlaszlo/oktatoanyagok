<?php

namespace App\Policies;

use App\Models\Category;
use App\Models\User;

// A kategóriák közösek: létrehozni, módosítani, törölni csak az admin tud.
// Itt nincs tulajdonos, ezért minden írási metódus egyszerűen az is_admin-t adja vissza.
class CategoryPolicy
{
    public function create(User $user): bool
    {
        return $user->is_admin;
    }

    public function update(User $user, Category $category): bool
    {
        return $user->is_admin;
    }

    public function delete(User $user, Category $category): bool
    {
        return $user->is_admin;
    }
}
