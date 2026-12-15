<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Illuminate\Notifications\Notifiable;
use Illuminate\Support\Facades\Storage;
use Laravel\Sanctum\HasApiTokens;

// 7. rész: bejelentkezés és admin szerep.
// Az is_admin szándékosan NEM fillable: így regisztrációkor senki nem teheti magát adminná.
#[Fillable(['name', 'email', 'password'])]
#[Hidden(['password', 'remember_token'])]
class User extends Authenticatable
{
    // HasApiTokens: a Sanctum tokenekhez (createToken(), currentAccessToken())
    use HasApiTokens, HasFactory, Notifiable;

    // Alapérték a modellen is, különben create() után null lenne a válaszban
    protected $attributes = [
        'is_admin' => false,
    ];

    protected function casts(): array
    {
        return [
            'email_verified_at' => 'datetime',
            'password' => 'hashed',
            'is_admin' => 'boolean', // adatbázisban 0/1, a kódban és a JSON-ban true/false
        ];
    }

    // A felhasználó jegyzetei (egy-a-többhöz)
    public function notes(): HasMany
    {
        return $this->hasMany(Note::class);
    }

    // 9. rész: a profilkép nyilvános címe (vagy null, ha nincs)
    public function avatarUrl(): ?string
    {
        return $this->avatar_path ? Storage::disk('public')->url($this->avatar_path) : null;
    }
}
