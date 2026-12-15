<?php

namespace App\Http\Controllers;

use App\Http\Requests\LoginRequest;
use App\Http\Requests\RegisterRequest;
use App\Http\Resources\UserResource;
use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Hash;

class AuthController extends Controller
{
    // POST /api/register
    public function register(RegisterRequest $request)
    {
        // A jelszót a 'hashed' cast titkosítja; az is_admin nincs a validált adatok között
        $user = User::create($request->validated());

        // 11. rész: a token 7 nap múlva lejár
        $token = $user->createToken('api-token', ['*'], now()->addDays(7))->plainTextToken;

        return response()->json([
            'user' => new UserResource($user),
            'token' => $token,
        ], 201);
    }

    // POST /api/login
    public function login(LoginRequest $request)
    {
        $user = User::where('email', $request->email)->first();

        // Nem áruljuk el, hogy az e-mail-cím vagy a jelszó volt-e rossz
        if (! $user || ! Hash::check($request->password, $user->password)) {
            return response()->json(['message' => 'Invalid email or password.'], 401);
        }

        // 11. rész: a token 7 nap múlva lejár ('*' = minden jogosultság)
        $token = $user->createToken('api-token', ['*'], now()->addDays(7))->plainTextToken;

        return response()->json([
            'user' => new UserResource($user),
            'token' => $token,
        ]);
    }

    // POST /api/logout
    public function logout(Request $request)
    {
        // Csak azt a tokent törli, amellyel ez a kérés érkezett (a többi eszköz bejelentkezve marad)
        $request->user()->currentAccessToken()->delete();

        return response()->noContent();
    }

    // GET /api/user
    public function me(Request $request)
    {
        return new UserResource($request->user());
    }
}
