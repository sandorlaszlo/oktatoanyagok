<?php

namespace App\Models;

use App\Enums\IdeaStatus;
use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Scope;
use Illuminate\Database\Eloquent\Builder;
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

    // 7. rész: a lista szűrése és rendezése egy helyen, a controller és a Livewire-komponens is ezt használja
    // 15. rész: elkészült vagy elutasított ötletre már nem lehet szavazni
    public function isOpen(): bool
    {
        return ! in_array($this->status, [IdeaStatus::Done, IdeaStatus::Rejected]);
    }

    // 12. rész: a withExists() és a loadExists() paramétere. A "voted" mezőbe kerül,
    // hogy ez a felhasználó szavazott-e már az ötletre (vendégnél mindig hamis).
    public static function votedBy(?User $user): array
    {
        return ['voters as voted' => fn (Builder $voters) => $voters->whereKey($user?->id)];
    }

    #[Scope]
    protected function filter(Builder $query, string $search, int $category, ?IdeaStatus $status, ?string $sort): void
    {
        if ($search !== '') {
            $query->whereAny(['title', 'body'], 'like', "%{$search}%");
        }

        if ($category > 0) {
            $query->where('category_id', $category);
        }

        if ($status !== null) {
            $query->where('status', $status);
        }

        match ($sort) {
            'newest' => $query->latest(),
            'title' => $query->orderBy('title'),
            default => $query->orderByDesc('voters_count'),
        };

        $query->orderBy('id');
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
