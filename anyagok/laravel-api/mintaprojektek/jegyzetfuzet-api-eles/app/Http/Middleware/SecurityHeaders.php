<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

class SecurityHeaders
{
    public function handle(Request $request, Closure $next): Response
    {
        $response = $next($request);

        // A böngésző ne "találgassa" a tartalom típusát (pl. ne futtasson szkriptként egy szövegfájlt)
        $response->headers->set('X-Content-Type-Options', 'nosniff');
        // A válasz nem jeleníthető meg más oldal keretében (iframe)
        $response->headers->set('X-Frame-Options', 'DENY');
        // Más oldalra lépéskor ne küldje el az előző címet
        $response->headers->set('Referrer-Policy', 'no-referrer');

        return $response;
    }
}
