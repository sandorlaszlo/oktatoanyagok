<?php

use App\Http\Controllers\AttachmentController;
use App\Http\Controllers\AuthController;
use App\Http\Controllers\AvatarController;
use App\Http\Controllers\CategoryController;
use App\Http\Controllers\ExportController;
use App\Http\Controllers\HealthController;
use App\Http\Controllers\NoteController;
use App\Http\Controllers\NoteQueryBuilderController;
use App\Http\Controllers\NotificationController;
use App\Http\Controllers\PasswordResetController;
use App\Http\Controllers\ShareNoteController;
use App\Http\Controllers\StatsController;
use App\Http\Controllers\TagController;
use App\Http\Controllers\TokenController;
use App\Http\Controllers\TrashController;
use Illuminate\Support\Facades\Route;

// 11. rész: a bejelentkezést és a jelszó-visszaállítást szigorúbban korlátozzuk
Route::middleware('throttle:login')->group(function () {
    Route::post('register', [AuthController::class, 'register']);
    Route::post('login', [AuthController::class, 'login']);
    Route::post('forgot-password', [PasswordResetController::class, 'forgot']);
    Route::post('reset-password', [PasswordResetController::class, 'reset']);
});

// Nyilvános végpontok
Route::apiResource('categories', CategoryController::class)->only(['index', 'show']);
Route::apiResource('tags', TagController::class)->only(['index']);

// 14. rész: részletes állapot a figyelőrendszernek
Route::get('health', HealthController::class);

// 7. rész: csak érvényes tokennel, különben 401
Route::middleware(['auth:sanctum', 'deprecated:2027-06-30'])->group(function () {
    Route::post('logout', [AuthController::class, 'logout']);
    Route::get('user', [AuthController::class, 'me']);

    // Kategóriák írása: csak az admin (CategoryPolicy)
    Route::apiResource('categories', CategoryController::class)->only(['store', 'update', 'destroy']);

    // Olvasás: bármely érvényes tokennel
    Route::get('categories/{category}/notes', [CategoryController::class, 'notes']);
    Route::get('notes-qb', NoteQueryBuilderController::class);
    Route::get('stats', StatsController::class);
    Route::apiResource('notes', NoteController::class)->only(['index', 'show']);
    Route::get('notes/{note}/attachments', [AttachmentController::class, 'index'])
        ->name('notes.attachments.index');
    Route::get('notes/{note}/attachments/{attachment}/download', [AttachmentController::class, 'download'])
        ->scopeBindings()
        ->name('notes.attachments.download');
    Route::get('notifications', [NotificationController::class, 'index']);
    Route::get('trash', [TrashController::class, 'index']);

    // Módosítás: csak 'notes:write' jogosultságú tokennel (11. rész)
    Route::middleware('abilities:notes:write')->group(function () {
        // 6. rész: több jegyzet áthelyezése
        Route::post('notes/move', [NoteController::class, 'move']);
        Route::apiResource('notes', NoteController::class)->only(['store', 'update', 'destroy']);
        Route::apiResource('tags', TagController::class)->only(['store']);

        // 9. rész: fájlok
        // scoped(): a {attachment} csak a {note} saját csatolmánya lehet, különben 404
        Route::apiResource('notes.attachments', AttachmentController::class)
            ->only(['store', 'destroy'])
            ->scoped(['attachment' => 'id']);
        Route::post('user/avatar', [AvatarController::class, 'update']);
        Route::delete('user/avatar', [AvatarController::class, 'destroy']);

        // 10. rész: háttérfeladatok
        Route::post('notes/{note}/share', ShareNoteController::class);
        Route::post('notes/export', [ExportController::class, 'store']);
        Route::post('notifications/read', [NotificationController::class, 'markAllRead']);

        // 13. rész: kuka. withTrashed(): a {note} a törölt jegyzetek között is keres
        Route::post('trash/{note}/restore', [TrashController::class, 'restore'])->withTrashed();
        Route::delete('trash/{note}', [TrashController::class, 'destroy'])->withTrashed();
    });

    // 11. rész: saját tokenek (API-kulcsok)
    Route::get('tokens', [TokenController::class, 'index']);
    Route::post('tokens', [TokenController::class, 'store']);
    Route::delete('tokens/{id}', [TokenController::class, 'destroy']);
});
