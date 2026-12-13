<?php

namespace App\Http\Controllers;

use App\Http\Requests\UpdateAvatarRequest;
use App\Http\Resources\UserResource;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Storage;

class AvatarController extends Controller
{
    // POST /api/user/avatar   (multipart/form-data, mező: avatar)
    public function update(UpdateAvatarRequest $request)
    {
        $user = $request->user();

        // A régi kép törlése, ha volt
        if ($user->avatar_path) {
            Storage::disk('public')->delete($user->avatar_path);
        }

        // A profilkép nyilvános: a public tárolóra kerül
        $user->avatar_path = $request->file('avatar')->store('avatars', 'public');
        $user->save();

        return new UserResource($user);
    }

    // DELETE /api/user/avatar
    public function destroy(Request $request)
    {
        $user = $request->user();

        if ($user->avatar_path) {
            Storage::disk('public')->delete($user->avatar_path);
            $user->avatar_path = null;
            $user->save();
        }

        return response()->noContent();
    }
}
