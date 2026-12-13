<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;

class NotificationController extends Controller
{
    // GET /api/notifications  – a bejelentkezett felhasználó értesítései
    public function index(Request $request)
    {
        $notifications = $request->user()->notifications()->limit(20)->get();

        return response()->json([
            'unread' => $request->user()->unreadNotifications()->count(),
            'data' => $notifications->map(fn ($n) => [
                'id' => $n->id,
                'data' => $n->data,
                'read' => $n->read_at !== null,
                'created' => $n->created_at->format('Y-m-d H:i'),
            ]),
        ]);
    }

    // POST /api/notifications/read  – mind olvasott
    public function markAllRead(Request $request)
    {
        $request->user()->unreadNotifications->markAsRead();

        return response()->noContent();
    }
}
