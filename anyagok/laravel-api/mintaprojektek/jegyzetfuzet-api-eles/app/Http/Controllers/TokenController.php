<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;

// Saját API-kulcsok (tokenek) kezelése, pl. egy külső programhoz vagy szkripthez
class TokenController extends Controller
{
    // GET /api/tokens
    public function index(Request $request)
    {
        return response()->json([
            'data' => $request->user()->tokens()->latest('id')->get()->map(fn ($t) => [
                'id' => $t->id,
                'name' => $t->name,
                'abilities' => $t->abilities,
                'last_used' => $t->last_used_at?->format('Y-m-d H:i'),
                'expires' => $t->expires_at?->format('Y-m-d H:i'),
            ]),
        ]);
    }

    // POST /api/tokens   {"name": "backup script", "read_only": true}
    public function store(Request $request)
    {
        $data = $request->validate([
            'name' => ['required', 'string', 'max:100'],
            'read_only' => ['boolean'],
        ]);

        // Csak olvasó token: módosítani nem tud (lásd az abilities middleware-t az útvonalaknál)
        $abilities = ($data['read_only'] ?? false) ? ['notes:read'] : ['notes:read', 'notes:write'];

        $token = $request->user()->createToken($data['name'], $abilities, now()->addDays(30));

        return response()->json([
            'token' => $token->plainTextToken, // csak most látható, később nem kérhető le újra
            'abilities' => $abilities,
            'expires' => $token->accessToken->expires_at->format('Y-m-d H:i'),
        ], 201);
    }

    // DELETE /api/tokens/{id}
    public function destroy(Request $request, int $id)
    {
        // Csak a saját tokenjei között keres, így más tokenjét nem törölheti
        $request->user()->tokens()->where('id', $id)->firstOrFail()->delete();

        return response()->noContent();
    }
}
