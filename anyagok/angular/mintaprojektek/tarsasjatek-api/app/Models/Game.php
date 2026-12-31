<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Model;

#[Fillable([
    'name', 'category', 'min_players', 'max_players', 'play_time',
    'rating', 'tags', 'lent', 'price', 'purchased_at',
])]
class Game extends Model
{
    protected $attributes = [
        'lent' => false,
    ];

    protected function casts(): array
    {
        return [
            'tags' => 'array',          // JSON az adatbázisban, tömb a kódban
            'lent' => 'boolean',
            'purchased_at' => 'date',
        ];
    }
}
