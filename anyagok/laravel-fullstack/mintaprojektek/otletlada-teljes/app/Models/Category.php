<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

#[Fillable(['name'])]
class Category extends Model
{
    use HasFactory;

    // Egy kategóriában több ötlet lehet (1:N)
    public function ideas(): HasMany
    {
        return $this->hasMany(Idea::class);
    }
}
