<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Illuminate\Notifications\Notifiable;

#[Fillable(['name', 'email', 'password'])]
#[Hidden(['password', 'remember_token'])]
class User extends Authenticatable
{
    use HasFactory, Notifiable;

    protected function casts(): array
    {
        return [
            'email_verified_at' => 'datetime',
            'password' => 'hashed',
        ];
    }

    // Az általa beküldött ötletek (1:N)
    public function ideas(): HasMany
    {
        return $this->hasMany(Idea::class);
    }

    // Az ötletek, amelyekre szavazott (N:M a votes táblán át)
    public function votedIdeas(): BelongsToMany
    {
        return $this->belongsToMany(Idea::class, 'votes')->withTimestamps();
    }
}
