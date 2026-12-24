<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

// Pontosan ezek a mezők jutnak el a böngészőbe, semmi más
class IdeaResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'title' => $this->title,
            'body' => $this->body,
            'status' => $this->status->value,
            'category_id' => $this->category_id,
            'category' => $this->category->name,
            'user' => $this->user->name, // csak a név, az e-mail-cím nem
            'created' => $this->created_at->translatedFormat('Y. F j.'),
            'votes' => $this->whenCounted('voters'),
            // Szavazott-e már rá a belépett felhasználó (Idea::votedBy)
            'voted' => (bool) $this->voted,
            // 12. rész: a policy válaszai, hogy a felület tudja, melyik gomb látszódjon
            'can' => [
                'vote' => $request->user() !== null && $this->isOpen(),
                'update' => $request->user()?->can('update', $this->resource) ?? false,
                'delete' => $request->user()?->can('delete', $this->resource) ?? false,
                'changeStatus' => $request->user()?->can('changeStatus', $this->resource) ?? false,
            ],
            'comments_count' => $this->whenCounted('comments'),
            // Csak akkor, ha a controller betöltötte (részletek oldal)
            'comments' => CommentResource::collection($this->whenLoaded('comments')),
        ];
    }
}
