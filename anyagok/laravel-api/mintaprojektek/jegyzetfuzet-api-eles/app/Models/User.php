<?php

namespace App\Models;

// use Illuminate\Contracts\Auth\MustVerifyEmail;
use Database\Factories\UserFactory;
use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Illuminate\Notifications\Notifiable;
use Illuminate\Support\Facades\Storage;
use Laravel\Sanctum\HasApiTokens;

// v1 - 1. rész: a users tábla a Laravel alaptáblája volt, nem használtuk
// v2 - 2. rész: bejelentkezés, admin szerep, saját parkolások
// Az is_admin szándékosan NEM fillable: így regisztrációkor senki nem teheti magát adminná
#[Fillable(['name', 'email', 'password'])]
#[Hidden(['password', 'remember_token'])]
class User extends Authenticatable
{
    // v1 - 1. rész
    // use HasFactory, Notifiable;

    // v2 - 2. rész: HasApiTokens a Sanctum tokenekhez (createToken(), currentAccessToken())
    /** @use HasFactory<UserFactory> */
    use HasApiTokens, HasFactory, Notifiable;

    /**
     * Alapérték a modellen is: az adatbázis default(false)-t ad, de a create() után
     * a modell ezt nem olvassa vissza, így a válaszban null jelenne meg.
     *
     * @var array<string, mixed>
     */
    protected $attributes = [
        'is_admin' => false,
    ];

    /**
     * Get the attributes that should be cast.
     *
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return [
            'email_verified_at' => 'datetime',
            'password' => 'hashed',
            // Az adatbázisban 0/1, a kódban és a JSON-ban true/false
            'is_admin' => 'boolean',
        ];
    }

    /**
     * A felhasználó parkolásai (egy-a-többhöz kapcsolat).
     */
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
