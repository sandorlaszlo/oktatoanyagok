<?php

namespace App\Http\Controllers;

use App\Jobs\ExportNotesJob;
use Illuminate\Http\Request;

class ExportController extends Controller
{
    // POST /api/notes/export
    public function store(Request $request)
    {
        // A feladat a sorba kerül, a válasz azonnal megy
        ExportNotesJob::dispatch($request->user());

        return response()->json(['message' => 'Export started. You will be notified when it is ready.'], 202);
    }
}
