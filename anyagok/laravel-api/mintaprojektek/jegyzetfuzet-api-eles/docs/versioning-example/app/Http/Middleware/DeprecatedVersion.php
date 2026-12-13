<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Illuminate\Support\Carbon;
use Symfony\Component\HttpFoundation\Response;

// Elavult API-verzió jelzése a válasz fejléceiben.
// Használat: ->middleware('deprecated:2027-06-30')  (a megszűnés napja)
class DeprecatedVersion
{
    public function handle(Request $request, Closure $next, string $sunset): Response
    {
        $response = $next($request);

        // Deprecation: az API elavult (RFC 9745: "@" + Unix-időbélyeg, mióta elavult)
        $response->headers->set('Deprecation', '@'.Carbon::parse('2026-12-01')->getTimestamp());
        // Sunset: ekkor szűnik meg (RFC 8594, HTTP-dátum formátumban)
        $response->headers->set('Sunset', Carbon::parse($sunset)->toRfc7231String());
        // Hol található az utód
        $response->headers->set('Link', '</api/v2>; rel="successor-version"');

        return $response;
    }
}
