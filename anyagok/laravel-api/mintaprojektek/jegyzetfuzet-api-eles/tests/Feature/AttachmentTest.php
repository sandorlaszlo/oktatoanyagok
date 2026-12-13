<?php

use App\Models\Attachment;
use App\Models\Note;
use App\Models\User;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;

beforeEach(function () {
    // Valódi lemez helyett ideiglenes, a teszt végén eltűnő tároló
    Storage::fake('local');
    Storage::fake('public');

    $this->user = User::factory()->create();
    $this->note = Note::factory()->for($this->user)->create();
});

test('pdf csatolható a saját jegyzethez', function () {
    $file = UploadedFile::fake()->create('szamla.pdf', 300, 'application/pdf'); // 300 KB

    $response = $this->actingAs($this->user, 'sanctum')
        ->postJson("/api/notes/{$this->note->id}/attachments", ['file' => $file]);

    $response->assertCreated()
        ->assertJsonPath('data.original_name', 'szamla.pdf')
        ->assertJsonPath('data.mime_type', 'application/pdf');

    $attachment = Attachment::first();
    Storage::disk('local')->assertExists($attachment->path);
    expect($attachment->path)->toStartWith("attachments/{$this->note->id}/");
});

test('túl nagy és rossz típusú fájl: 422', function () {
    $big = UploadedFile::fake()->create('nagy.pdf', 3000, 'application/pdf');
    $exe = UploadedFile::fake()->create('virus.exe', 10, 'application/x-msdownload');

    $r1 = $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$this->note->id}/attachments", ['file' => $big]);
    $r2 = $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$this->note->id}/attachments", ['file' => $exe]);
    $r3 = $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$this->note->id}/attachments", ['file' => 'nem fájl']);
    $r1->assertStatus(422);
    $r2->assertStatus(422);
    $r3->assertStatus(422);
    expect(Storage::disk('local')->allFiles())->toBeEmpty();
});

test('más jegyzetéhez nem lehet csatolni', function () {
    $other = Note::factory()->create();
    $this->actingAs($this->user, 'sanctum')
        ->postJson("/api/notes/{$other->id}/attachments", ['file' => UploadedFile::fake()->create('a.pdf', 10, 'application/pdf')])
        ->assertForbidden();
});

test('letöltés eredeti néven, és más nem töltheti le', function () {
    $file = UploadedFile::fake()->create('szamla.pdf', 10, 'application/pdf');
    $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$this->note->id}/attachments", ['file' => $file]);
    $a = Attachment::first();

    $r = $this->actingAs($this->user, 'sanctum')->get("/api/notes/{$this->note->id}/attachments/{$a->id}/download");
    $r->assertOk()->assertDownload('szamla.pdf');

    $stranger = User::factory()->create();
    $this->app['auth']->forgetGuards();
    $this->actingAs($stranger, 'sanctum')->getJson("/api/notes/{$this->note->id}/attachments/{$a->id}/download")->assertForbidden();
});

test('másik jegyzet csatolmánya: 404 (scoped)', function () {
    $other = Note::factory()->for($this->user)->create();
    $a = Attachment::factory()->for($other)->create();
    $this->actingAs($this->user, 'sanctum')
        ->deleteJson("/api/notes/{$this->note->id}/attachments/{$a->id}")->assertNotFound();
    $this->actingAs($this->user, 'sanctum')
        ->getJson("/api/notes/{$this->note->id}/attachments/{$a->id}/download")->assertNotFound();
});

test('lista és törlés', function () {
    $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$this->note->id}/attachments", ['file' => UploadedFile::fake()->create('a.txt', 1, 'text/plain')]);
    $this->actingAs($this->user, 'sanctum')->getJson("/api/notes/{$this->note->id}/attachments")->assertOk()->assertJsonCount(1, 'data');
    $a = Attachment::first();
    $this->actingAs($this->user, 'sanctum')->deleteJson("/api/notes/{$this->note->id}/attachments/{$a->id}")->assertNoContent();
    Storage::disk('local')->assertMissing($a->path);
    $this->assertDatabaseCount('attachments', 0);
});

test('jegyzet törlésekor a fájlok is törlődnek', function () {
    $this->actingAs($this->user, 'sanctum')->postJson("/api/notes/{$this->note->id}/attachments", ['file' => UploadedFile::fake()->create('a.pdf', 5, 'application/pdf')]);
    $path = Attachment::first()->path;

    // 13. rész: a sima törlés csak a kukába teszi a jegyzetet, a fájl megmarad
    $this->actingAs($this->user, 'sanctum')->deleteJson("/api/notes/{$this->note->id}")->assertNoContent();
    Storage::disk('local')->assertExists($path);

    // A végleges törlés a fájlt és a csatolmány sorát is törli
    $this->actingAs($this->user, 'sanctum')->deleteJson("/api/trash/{$this->note->id}")->assertNoContent();
    Storage::disk('local')->assertMissing($path);
    $this->assertDatabaseCount('attachments', 0);
});

test('profilkép feltöltése a public tárolóra', function () {
    $img = UploadedFile::fake()->image('en.jpg', 200, 200);
    $r = $this->actingAs($this->user, 'sanctum')->postJson('/api/user/avatar', ['avatar' => $img]);
    $r->assertOk();
    $path = $this->user->fresh()->avatar_path;
    Storage::disk('public')->assertExists($path);
    $small = UploadedFile::fake()->image('kicsi.jpg', 50, 50);
    $r2 = $this->actingAs($this->user, 'sanctum')->postJson('/api/user/avatar', ['avatar' => $small]);
    $pdf = UploadedFile::fake()->create('a.pdf', 5, 'application/pdf');
    // csere: a régi törlődik
    $this->actingAs($this->user, 'sanctum')->postJson('/api/user/avatar', ['avatar' => UploadedFile::fake()->image('uj.png', 300, 300)])->assertOk();
    Storage::disk('public')->assertMissing($path);
});
