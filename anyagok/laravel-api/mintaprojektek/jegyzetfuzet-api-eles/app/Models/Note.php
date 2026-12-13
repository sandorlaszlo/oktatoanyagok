<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Prunable;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\SoftDeletes;
use Illuminate\Support\Facades\Storage;

#[Fillable(['user_id', 'category_id', 'title', 'body'])]
class Note extends Model
{
    use HasFactory, Prunable, SoftDeletes;

    protected static function booted(): void
    {
        // 13. rész: soft delete mellett a fájlokat csak a VÉGLEGES törléskor töröljük,
        // különben a visszaállított jegyzet csatolmányai elvesznének.
        // (Az adatbázis sorait a cascadeOnDelete törli, a fájlokat nem.)
        static::forceDeleting(function (Note $note) {
            Storage::deleteDirectory("attachments/{$note->id}");
        });
    }

    // Melyik jegyzetek törlődjenek véglegesen (php artisan model:prune):
    // a 30 napnál régebben a kukába tettek
    public function prunable(): Builder
    {
        return static::onlyTrashed()->where('deleted_at', '<=', now()->subDays(30));
    }

    public function category(): BelongsTo
    {
        return $this->belongsTo(Category::class);
    }

    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class);
    }

    public function attachments(): HasMany
    {
        return $this->hasMany(Attachment::class);
    }
}
