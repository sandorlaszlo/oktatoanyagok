<?php

namespace App\Models;

use App\Enums\IdeaStatus;
use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;

// A status és a user_id nincs a listában: ezeket nem űrlapból kapjuk
#[Fillable(['category_id', 'title', 'body'])]
class Idea extends Model
{
    use HasFactory;

    protected $attributes = [
        'status' => 'new',
    ];

    protected function casts(): array
    {
        return [
            // Az adatbázisban szöveg, a kódban IdeaStatus objektum
            'status' => IdeaStatus::class,
        ];
    }

    public function category(): BelongsTo
    {
        return $this->belongsTo(Category::class);
    }

    // Aki beküldte
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class);
    }

    public function comments(): HasMany
    {
        return $this->hasMany(Comment::class);
    }

    // Akik szavaztak rá (N:M, a kapcsolótábla neve votes)
    public function voters(): BelongsToMany
    {
        return $this->belongsToMany(User::class, 'votes')->withTimestamps();
    }
}
