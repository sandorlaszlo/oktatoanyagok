<?php

namespace App\Http\Controllers;

use App\Http\Requests\LoginRequest;
use App\Http\Resources\UserResource;
use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Hash;

class AuthController extends Controller
{
    // POST /api/login – siker: 200, { user, token }; rossz adatok: 401
    public function login(LoginRequest $request)
    {
        $user = User::where('email', $request->email)->first();

        // Nem áruljuk el, hogy az e-mail-cím vagy a jelszó volt-e rossz
        if (! $user || ! Hash::check($request->password, $user->password)) {
            return response()->json(['message' => 'Hibás e-mail-cím vagy jelszó.'], 401);
        }

        $token = $user->createToken('angular')->plainTextToken;

        return response()->json([
            'user' => new UserResource($user),
            'token' => $token,
        ]);
    }

    // POST /api/logout – csak azt a tokent törli, amellyel a kérés érkezett
    public function logout(Request $request)
    {
        $request->user()->currentAccessToken()->delete();

        return response()->noContent();
    }

    // GET /api/user – ki van bejelentkezve ezzel a tokennel?
    public function me(Request $request)
    {
        return new UserResource($request->user());
    }
}
