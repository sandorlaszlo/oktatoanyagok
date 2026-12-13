<?php

namespace App\Http\Controllers;

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Throwable;

// GET /api/health – részletes állapot a figyelőrendszernek (monitoring)
class HealthController extends Controller
{
    public function __invoke()
    {
        $checks = [
            'database' => $this->check(fn () => DB::select('select 1')),
            'cache' => $this->check(function () {
                Cache::put('health-check', 'ok', 10);
                if (Cache::get('health-check') !== 'ok') {
                    throw new \RuntimeException('Cache read failed');
                }
            }),
        ];

        // Hány feladat vár a sorban (ha nagyon sok, valószínűleg nem fut a worker)
        $pendingJobs = rescue(fn () => DB::table('jobs')->count(), null, false);

        $healthy = ! in_array(false, $checks, true);

        return response()->json([
            'status' => $healthy ? 'ok' : 'error',
            'checks' => $checks,
            'pending_jobs' => $pendingJobs,
        ], $healthy ? 200 : 503);
    }

    private function check(callable $callback): bool
    {
        try {
            $callback();

            return true;
        } catch (Throwable $e) {
            report($e); // a hiba a naplóba kerül

            return false;
        }
    }
}
