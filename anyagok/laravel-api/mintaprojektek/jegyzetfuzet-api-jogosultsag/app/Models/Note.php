<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;

// 7. rész: a user_id is fillable, mert a controller tölti ki (a kérésből soha nem jöhet)
#[Fillable(['user_id', 'category_id', 'title', 'body', 'is_pinned'])]
#[Hidden(['updated_at'])]
class Note extends Model
{
    use HasFactory;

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
}
