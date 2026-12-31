<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

// A válasz alakja pontosan az, amit az Angular BoardGame interfésze vár:
// camelCase kulcsok, a dátum ÉÉÉÉ-HH-NN szövegként.
class GameResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'category' => $this->category,
            'minPlayers' => $this->min_players,
            'maxPlayers' => $this->max_players,
            'playTime' => $this->play_time,
            'rating' => $this->rating,
            'tags' => $this->tags,
            'lent' => $this->lent,
            'price' => $this->price,
            'purchasedAt' => $this->purchased_at->format('Y-m-d'),
        ];
    }
}
