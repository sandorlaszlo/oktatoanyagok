<?php

namespace App\Http\Controllers;

use App\Http\Requests\RegisterRequest;
use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;

class AuthController extends Controller
{
    // GET /register
    public function showRegister()
    {
        return view('auth.register');
    }

    // POST /register – új felhasználó, és rögtön be is lép
    public function register(RegisterRequest $request)
    {
        // A jelszót a User modell 'hashed' castja titkosítja
        $user = User::create($request->validated());

        Auth::login($user);
        $request->session()->regenerate();

        return redirect()->route('ideas.index')->with('success', "Szia, {$user->name}! A regisztráció sikerült.");
    }

    // GET /login
    public function showLogin()
    {
        return view('auth.login');
    }

    // POST /login
    public function login(Request $request)
    {
        $credentials = $request->validate([
            'email' => ['required', 'email'],
            'password' => ['required'],
        ]);

        // attempt(): megkeresi a felhasználót, összeveti a jelszót, és siker esetén belépteti
        if (! Auth::attempt($credentials, $request->boolean('remember'))) {
            return back()
                ->withErrors(['email' => 'Hibás e-mail-cím vagy jelszó.'])
                ->onlyInput('email'); // a jelszót nem küldjük vissza az űrlapra
        }

        $request->session()->regenerate(); // új session-azonosító belépéskor

        // Oda, ahová eredetileg indult; ha nincs ilyen, a listára
        return redirect()->intended(route('ideas.index'));
    }

    // POST /logout
    public function logout(Request $request)
    {
        Auth::logout();

        $request->session()->invalidate();
        $request->session()->regenerateToken();

        return redirect()->route('ideas.index')->with('success', 'Kiléptél.');
    }
}
