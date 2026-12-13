<?php

use App\Events\NoteShared;
use App\Jobs\ExportNotesJob;
use App\Listeners\SendNoteSharedMail;
use App\Mail\NoteSharedMail;
use App\Models\Note;
use App\Models\User;
use App\Notifications\ExportReady;
use Illuminate\Events\CallQueuedListener;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;

beforeEach(function () {
    $this->user = User::factory()->create(['name' => 'Anna']);
    $this->note = Note::factory()->for($this->user)->create(['title' => 'Shopping list']);
});

test('megosztás: 202 és az esemény elindul', function () {
    Event::fake();

    $r = $this->actingAs($this->user, 'sanctum')
        ->postJson("/api/notes/{$this->note->id}/share", ['email' => 'friend@example.com']);
    $r->assertStatus(202);

    Event::assertDispatched(NoteShared::class, fn ($e) => $e->email === 'friend@example.com' && $e->note->is($this->note));
    Event::assertListening(NoteShared::class, SendNoteSharedMail::class);
});

test('megosztás: a listener a sorba kerül', function () {
    Queue::fake();
    $this->actingAs($this->user, 'sanctum')
        ->postJson("/api/notes/{$this->note->id}/share", ['email' => 'friend@example.com'])->assertStatus(202);
    Queue::assertPushed(CallQueuedListener::class, fn ($job) => $job->class === SendNoteSharedMail::class);
});

test('megosztás: a levél tényleg elmegy (sync sor)', function () {
    Mail::fake();
    $this->actingAs($this->user, 'sanctum')
        ->postJson("/api/notes/{$this->note->id}/share", ['email' => 'friend@example.com'])->assertStatus(202);

    Mail::assertSent(NoteSharedMail::class, function ($mail) {
        return $mail->hasTo('friend@example.com')
            && $mail->hasSubject('Anna shared a note with you');
    });
});

test('megosztás: a levél tartalma', function () {
    $mail = new NoteSharedMail($this->note, $this->user);
    $mail->assertSeeInText('Shopping list');
    $mail->assertSeeInText('Anna shared this note with you.');
});

test('megosztás: hibás e-mail és idegen jegyzet', function () {
    Event::fake();
    $r = $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$this->note->id}/share", ['email' => 'nem-email']);
    $r->assertStatus(422);
    $other = Note::factory()->create();
    $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$other->id}/share", ['email' => 'a@b.hu'])->assertForbidden();
    Event::assertNotDispatched(NoteShared::class);
});

test('export: a feladat a sorba kerül', function () {
    Queue::fake();
    $r = $this->actingAs($this->user, 'sanctum')->postJson('/api/notes/export');
    $r->assertStatus(202);
    Queue::assertPushed(ExportNotesJob::class, fn ($job) => $job->user->is($this->user));
    Queue::assertCount(1);
});

test('export: a feladat fájlt ír és értesít', function () {
    Storage::fake('local');
    Notification::fake();
    Note::factory()->for($this->user)->create(['title' => 'Say "hi"']);

    // A feladat közvetlen futtatása, sor nélkül
    (new ExportNotesJob($this->user))->handle();

    $files = Storage::allFiles("exports/{$this->user->id}");
    expect($files)->toHaveCount(1);
    Notification::assertSentTo($this->user, ExportReady::class, fn ($n, $channels) => $n->count === 2 && $channels === ['database', 'mail']);
});

test('értesítések lekérdezése és olvasottra állítása', function () {
    Storage::fake('local');
    Mail::fake();
    (new ExportNotesJob($this->user))->handle();
    $r = $this->actingAs($this->user, 'sanctum')->getJson('/api/notifications');
    $r->assertOk()->assertJsonPath('unread', 1)->assertJsonPath('data.0.data.type', 'export_ready');
    $this->actingAs($this->user, 'sanctum')->postJson('/api/notifications/read')->assertNoContent();
    $this->actingAs($this->user, 'sanctum')->getJson('/api/notifications')->assertJsonPath('unread', 0);
});

test('régi exportok törlése parancs', function () {
    Storage::fake('local');
    Storage::put('exports/1/old.csv', 'x');
    Storage::put('exports/1/new.csv', 'y');
    // A régi fájl módosítási idejét 10 nappal korábbra állítjuk
    touch(Storage::path('exports/1/old.csv'), now()->subDays(10)->getTimestamp());

    $this->artisan('notes:prune-exports')
        ->expectsOutput('Deleted 1 export file(s).')
        ->assertSuccessful();

    Storage::assertMissing('exports/1/old.csv');
    Storage::assertExists('exports/1/new.csv');
});
