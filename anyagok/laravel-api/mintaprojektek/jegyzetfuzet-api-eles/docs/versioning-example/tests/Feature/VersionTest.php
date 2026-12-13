<?php

use App\Models\Note;
use App\Models\User;

test('v1 és v2', function () {
    $user = User::factory()->create();
    $note = Note::factory()->for($user)->create(['title' => 'Shopping list']);

    // v1: a régi szerkezet, elavulási fejlécekkel
    $this->actingAs($user, 'sanctum')->getJson("/api/v1/notes/{$note->id}")
        ->assertOk()
        ->assertJsonStructure(['data' => ['id', 'category_id', 'category_name', 'title', 'body']])
        ->assertHeader('Sunset', 'Wed, 30 Jun 2027 00:00:00 GMT')
        ->assertHeader('Link', '</api/v2>; rel="successor-version"');

    // v2: beágyazott kategória, elavulási fejléc nélkül
    $this->actingAs($user, 'sanctum')->getJson("/api/v2/notes/{$note->id}")
        ->assertOk()
        ->assertJsonStructure(['data' => ['id', 'title', 'body', 'category' => ['id', 'name'], 'created_at']])
        ->assertHeaderMissing('Deprecation');

    // verzió nélkül nincs ilyen útvonal
    $this->actingAs($user, 'sanctum')->getJson("/api/notes/{$note->id}")->assertNotFound();
});
