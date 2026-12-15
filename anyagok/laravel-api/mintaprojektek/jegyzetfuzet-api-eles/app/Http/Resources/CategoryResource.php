<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class CategoryResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'max_notes' => $this->max_notes,
            // Csak akkor jelenik meg, ha a controller megszámolta (withCount / loadCount)
            'notes_count' => $this->whenCounted('notes'),
            // Számított mező: megtelt-e már (csak ha ismerjük a darabszámot)
            'full' => $this->whenCounted('notes', fn () => $this->notes_count >= $this->max_notes),
            // Csak akkor, ha a controller betöltötte (with / load)
            'notes' => NoteResource::collection($this->whenLoaded('notes')),
        ];
    }
}
