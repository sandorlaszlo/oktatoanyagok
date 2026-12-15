<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class NoteResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'user_id' => $this->user_id, // 7. rész: a tulajdonos
            'category_id' => $this->category_id,
            // A kategória neve csak akkor, ha előre betöltöttük (különben N+1 lekérdezés)
            'category_name' => $this->whenLoaded('category', fn () => $this->category->name),
            'title' => $this->title,
            'body' => $this->body,
            'is_pinned' => $this->is_pinned,
            // A címkék neveit egy egyszerű tömbként adjuk vissza
            'tags' => $this->whenLoaded('tags', fn () => $this->tags->pluck('name')),
            'created' => $this->created_at?->format('Y-m-d H:i'),
        ];
    }
}
