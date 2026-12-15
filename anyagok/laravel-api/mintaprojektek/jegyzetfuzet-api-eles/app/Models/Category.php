<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

#[Fillable(['name', 'max_notes'])]
#[Hidden(['created_at', 'updated_at'])]
class Category extends Model
{
    use HasFactory;

    // Ugyanaz az alapérték, mint az adatbázisban: így create() után sem null
    protected $attributes = [
        'max_notes' => 10,
    ];

    // Egy kategóriában sok jegyzet van (egy-a-többhöz)
    public function notes(): HasMany
    {
        return $this->hasMany(Note::class);
    }
}
