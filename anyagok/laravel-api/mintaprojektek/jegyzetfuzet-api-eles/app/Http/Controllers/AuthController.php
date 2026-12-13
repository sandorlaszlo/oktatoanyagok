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
    /**
     * Regisztráció: új felhasználó, aki rögtön kap egy tokent is.
     * POST /api/register
     */
    public function register(RegisterRequest $request)
    {
        // A jelszót a User modell 'hashed' castja automatikusan titkosítja mentéskor.
        // Az is_admin nincs a validált adatok között (és nem is fillable), így senki nem teheti magát adminná.
        $user = User::create($request->validated());

        // 11. rész: a token 7 nap múlva lejár
        $token = $user->createToken('api-token', ['*'], now()->addDays(7))->plainTextToken;

        return response()->json([
            'user' => new UserResource($user),
            'token' => $token,
        ], 201);
    }

    /**
     * Bejelentkezés e-mail-címmel és jelszóval. Siker esetén tokent ad vissza.
     * POST /api/login
     */
    public function login(LoginRequest $request)
    {
        $user = User::where('email', $request->email)->first();

        // Hash::check: a beírt jelszót összeveti az adatbázisban tárolt titkosított jelszóval.
        // Szándékosan nem áruljuk el, hogy az e-mail-cím vagy a jelszó volt-e rossz.
        if (! $user || ! Hash::check($request->password, $user->password)) {
            return response()->json([
                'message' => 'Invalid email or password.',
            ], 401);
        }

        // 11. rész: a token 7 nap múlva lejár ('*' = minden jogosultság)
        $token = $user->createToken('api-token', ['*'], now()->addDays(7))->plainTextToken;

        return response()->json([
            'user' => new UserResource($user),
            'token' => $token,
        ]);
    }

    /**
     * Kijelentkezés: törli azt a tokent, amellyel a kérés érkezett.
     * POST /api/logout
     */
    public function logout(Request $request)
    {
        $request->user()->currentAccessToken()->delete();

        return response()->noContent();
    }

    /**
     * A bejelentkezett felhasználó adatai.
     * GET /api/user
     */
    public function me(Request $request)
    {
        return new UserResource($request->user());
    }
}
