<?php

namespace App\Http\Controllers;

use App\Models\Idea;
use Illuminate\Http\Request;

class VoteController extends Controller
{
    // POST /ideas/{idea}/vote – szavazat leadása vagy visszavonása
    public function toggle(Request $request, Idea $idea)
    {
        // toggle(): ha nincs sor a votes táblában, beszúrja, ha van, törli
        $idea->voters()->toggle($request->user()->id);

        return back();
    }
}
