<?php

namespace App\Http\Middleware;

use Illuminate\Http\Request;
use Inertia\Middleware;

class HandleInertiaRequests extends Middleware
{
    // A resources/views/app.blade.php: ebbe kerül az első betöltéskor a Vue-oldal
    protected $rootView = 'app';

    // 12. rész: ezeket minden oldal megkapja a saját adatai mellé
    public function share(Request $request): array
    {
        return [
            ...parent::share($request),
            'auth' => [
                // Csak ami a felületen kell. Vendégnél null.
                'user' => $request->user()?->only('id', 'name', 'is_admin'),
            ],
        ];
    }
}
