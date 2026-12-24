<?php

namespace App\Actions;

use App\Enums\IdeaStatus;
use App\Models\Idea;
use Illuminate\Http\Request;
use Illuminate\Pagination\LengthAwarePaginator;

// A szűrt, rendezett lista egy oldala. A webes lista és az API is ezt használja.
class SearchIdeas
{
    public function handle(Request $request): LengthAwarePaginator
    {
        return Idea::with(['category', 'user'])
            ->withCount(['voters', 'comments'])
            ->withExists(Idea::votedBy($request->user()))
            ->filter(
                $request->string('q')->trim()->value(),
                $request->integer('category'),
                $request->enum('status', IdeaStatus::class), // ismeretlen értéknél null
                $request->input('sort'),
            )
            ->paginate(5)
            ->withQueryString();
    }
}
