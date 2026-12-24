<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Illuminate\Notifications\Notifiable;
use Laravel\Sanctum\HasApiTokens;

// Az is_admin szándékosan nincs a listában: regisztrációval senki nem lehet admin
#[Fillable(['name', 'email', 'password'])]
#[Hidden(['password', 'remember_token'])]
class User extends Authenticatable
{
    // HasApiTokens: a 17. rész API-jához (createToken)
    use HasApiTokens, HasFactory, Notifiable;

    // Alapérték a modellen is, különben create() után null lenne
    protected $attributes = [
        'is_admin' => false,
    ];

    protected function casts(): array
    {
        return [
            'email_verified_at' => 'datetime',
            'password' => 'hashed',
            'is_admin' => 'boolean',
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
