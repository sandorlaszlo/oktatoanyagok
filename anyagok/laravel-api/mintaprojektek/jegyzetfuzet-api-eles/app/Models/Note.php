<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Prunable;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\SoftDeletes;
use Illuminate\Support\Facades\Storage;

// 7. rész: a user_id is fillable, mert a controller tölti ki (a kérésből soha nem jöhet)
#[Fillable(['user_id', 'category_id', 'title', 'body', 'is_pinned'])]
#[Hidden(['updated_at'])]
class Note extends Model
{
    // 13. rész: SoftDeletes (kuka) és Prunable (a régi kukás jegyzetek végleges törlése)
    use HasFactory, Prunable, SoftDeletes;

    protected $attributes = [
        'is_pinned' => false,
    ];

    protected function casts(): array
    {
        return [
            // Az adatbázisban 0/1, a kódban és a JSON-ban true/false
            'is_pinned' => 'boolean',
        ];
    }

    protected static function booted(): void
    {
        // 13. rész: soft delete mellett a fájlokat csak a VÉGLEGES törléskor töröljük,
        // különben a visszaállított jegyzet csatolmányai elvesznének.
        // (Az adatbázis sorait – csatolmányok, címkék – a cascadeOnDelete törli, a fájlokat nem.)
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

    // A jegyzet egy kategóriához tartozik
    public function category(): BelongsTo
    {
        return $this->belongsTo(Category::class);
    }

    // 7. rész: a jegyzet tulajdonosa
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class);
    }

    // Egy jegyzetnek több címkéje lehet, egy címke több jegyzeten (több-a-többhöz)
    public function tags(): BelongsToMany
    {
        return $this->belongsToMany(Tag::class)->withTimestamps();
    }

    // 9. rész: a jegyzet csatolmányai
    public function attachments(): HasMany
    {
        return $this->hasMany(Attachment::class);
    }
}
