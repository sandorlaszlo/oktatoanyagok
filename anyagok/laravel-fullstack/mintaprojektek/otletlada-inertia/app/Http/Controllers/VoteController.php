<?php

namespace App\Http\Controllers;

use App\Actions\ToggleVote;
use App\Models\Idea;
use Illuminate\Http\Request;

class VoteController extends Controller
{
    // POST /ideas/{idea}/vote – szavazat leadása vagy visszavonása
    public function toggle(Request $request, Idea $idea, ToggleVote $action)
    {
        $action->handle($request->user(), $idea);

        return back();
    }
}
