<?php

namespace App\Http\Controllers;

use App\Http\Requests\GameRequest;
use App\Http\Resources\GameResource;
use App\Models\Game;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;

class GameController extends Controller
{
    // GET /api/games, GET /api/games?name=cat, GET /api/games?category=Party
    public function index(Request $request)
    {
        $games = Game::query()
            ->when($request->query('name'), fn ($q, $name) => $q->where('name', 'like', "%{$name}%"))
            ->when($request->query('category'), fn ($q, $category) => $q->where('category', $category))
            ->orderBy('name')
            ->get();

        return GameResource::collection($games);
    }

    // GET /api/games/3 (nem létező id: 404)
    public function show(Game $game)
    {
        return new GameResource($game);
    }

    // POST /api/games – hibás adatnál 422, sikernél 201 és a mentett játék
    public function store(GameRequest $request)
    {
        $game = Game::create($request->gameData());

        return (new GameResource($game))->response()->setStatusCode(201);
    }

    // PUT vagy PATCH /api/games/3
    public function update(GameRequest $request, Game $game)
    {
        $game->update($request->gameData());

        return new GameResource($game);
    }

    // DELETE /api/games/3 – 204, üres válasz; nem adminnak 403 (GamePolicy)
    public function destroy(Game $game)
    {
        Gate::authorize('delete', $game);

        $game->delete();

        return response()->noContent();
    }
}
