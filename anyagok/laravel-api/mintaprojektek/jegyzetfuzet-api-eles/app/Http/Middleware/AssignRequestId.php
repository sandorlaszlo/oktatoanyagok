<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Context;
use Illuminate\Support\Str;
use Symfony\Component\HttpFoundation\Response;

// Minden kérés kap egy egyedi azonosítót. Ez bekerül minden naplósorba
// és a válasz fejlécébe, így egy hibabejelentés alapján a naplóban megtalálható.
class AssignRequestId
{
    public function handle(Request $request, Closure $next): Response
    {
        $id = (string) Str::uuid();

        // A Context adatai automatikusan minden naplóbejegyzéshez hozzáadódnak
        // (és a kérésből indított háttérfeladatokhoz is)
        Context::add('request_id', $id);

        $response = $next($request);
        $response->headers->set('X-Request-Id', $id);

        return $response;
    }
}
