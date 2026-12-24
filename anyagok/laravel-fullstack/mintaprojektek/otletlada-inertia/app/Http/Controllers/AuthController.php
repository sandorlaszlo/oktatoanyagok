<?php

namespace App\Http\Controllers;

use App\Http\Requests\RegisterRequest;
use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Inertia\Inertia;

class AuthController extends Controller
{
    // GET /register
    public function showRegister()
    {
        return Inertia::render('auth/Register');
    }

    // POST /register – új felhasználó, és rögtön be is lép
    public function register(RegisterRequest $request)
    {
        $user = User::create($request->validated()); // a jelszót a modell 'hashed' castja titkosítja

        Auth::login($user);
        $request->session()->regenerate();

        Inertia::flash('success', "Szia, {$user->name}! A regisztráció sikerült.");

        return redirect()->route('ideas.index');
    }

    // GET /login
    public function showLogin()
    {
        return Inertia::render('auth/Login');
    }

    // POST /login
    public function login(Request $request)
    {
        $credentials = $request->validate([
            'email' => ['required', 'email'],
            'password' => ['required'],
        ]);

        if (! Auth::attempt($credentials, $request->boolean('remember'))) {
            return back()->withErrors(['email' => 'Hibás e-mail-cím vagy jelszó.']);
        }

        $request->session()->regenerate();

        Inertia::flash('success', "Szia, {$request->user()->name}!");

        return redirect()->intended(route('ideas.index'));
    }

    // POST /logout
    public function logout(Request $request)
    {
        Auth::logout();

        $request->session()->invalidate();
        $request->session()->regenerateToken();

        Inertia::flash('success', 'Kiléptél.');

        return redirect()->route('ideas.index');
    }
}
