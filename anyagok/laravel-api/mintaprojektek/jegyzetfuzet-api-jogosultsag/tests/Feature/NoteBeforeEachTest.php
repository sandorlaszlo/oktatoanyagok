<?php

use App\Models\Note;
use App\Models\User;

// Minden teszt előtt lefut ebben a fájlban
beforeEach(function () {
    $this->user = User::factory()->create();
});

test('a saját jegyzet módosítható', function () {
    $note = Note::factory()->for($this->user)->create(['title' => 'Régi cím']);

    $this->actingAs($this->user, 'sanctum')
        ->patchJson("/api/notes/{$note->id}", ['title' => 'Új cím'])
        ->assertOk()
        ->assertJsonPath('data.title', 'Új cím');

    expect($note->fresh()->title)->toBe('Új cím');
});

it('nem engedi más jegyzetének törlését', function () {
    $note = Note::factory()->create();

    $this->actingAs($this->user, 'sanctum')
        ->deleteJson("/api/notes/{$note->id}")
        ->assertForbidden();

    $this->assertDatabaseHas('notes', ['id' => $note->id]);
});
