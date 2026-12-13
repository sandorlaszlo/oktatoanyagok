<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Password;
use Illuminate\Validation\ValidationException;

class PasswordResetController extends Controller
{
    // POST /api/forgot-password   {"email": "..."}
    public function forgot(Request $request)
    {
        $request->validate(['email' => ['required', 'email']]);

        // Levelet küld egy egyszer használható kóddal (token), ha van ilyen felhasználó
        Password::sendResetLink($request->only('email'));

        // Mindig ugyanazt válaszoljuk, így nem derül ki, hogy létezik-e a cím
        return response()->json([
            'message' => 'If the email address exists, a password reset link has been sent.',
        ]);
    }

    // POST /api/reset-password   {"token", "email", "password", "password_confirmation"}
    public function reset(Request $request)
    {
        $request->validate([
            'token' => ['required'],
            'email' => ['required', 'email'],
            'password' => ['required', 'string', 'min:8', 'confirmed'],
        ]);

        $status = Password::reset(
            $request->only('email', 'password', 'password_confirmation', 'token'),
            function (User $user, string $password) {
                $user->password = $password; // a 'hashed' cast titkosítja
                $user->save();

                // Minden korábbi token érvénytelen: aki ellopta, már nem használhatja
                $user->tokens()->delete();
            },
        );

        if ($status !== Password::PASSWORD_RESET) {
            throw ValidationException::withMessages(['email' => [__($status)]]);
        }

        return response()->json(['message' => 'Your password has been reset.']);
    }
}
