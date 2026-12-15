<?php

use App\Models\Category;
use App\Models\Note;
use App\Models\Tag;
use App\Models\User;

// Az 1–6. rész szabályai, most már bejelentkezett felhasználóval

beforeEach(function () {
    $this->user = User::factory()->create();
});

test('új jegyzet címkékkel', function () {
    $category = Category::factory()->create();
    $tags = Tag::factory()->count(2)->create();

    $this->actingAs($this->user, 'sanctum')
        ->postJson('/api/notes', [
            'category_id' => $category->id,
            'title' => 'Bevásárlás',
            'body' => 'Tej, kenyér',
            'tags' => $tags->pluck('id')->all(),
        ])
        ->assertCreated()
        ->assertJsonCount(2, 'data.tags');

    $this->assertDatabaseCount('note_tag', 2);
});

test('teli kategóriába nem kerülhet új jegyzet', function () {
    $category = Category::factory()->small()->create(); // max_notes = 2
    Note::factory()->count(2)->for($category)->create();

    $this->actingAs($this->user, 'sanctum')
        ->postJson('/api/notes', [
            'category_id' => $category->id,
            'title' => 'Harmadik',
            'body' => 'Már nem fér el',
        ])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['category_id']);
});

test('szűrés címkére: csak a saját jegyzetek közül', function () {
    $tag = Tag::factory()->create(['name' => 'fontos']);
    Note::factory()->for($this->user)->hasAttached($tag)->create();
    Note::factory()->for($this->user)->create();
    Note::factory()->hasAttached($tag)->create(); // másé

    $this->actingAs($this->user, 'sanctum')
        ->getJson('/api/notes?tag=fontos')
        ->assertOk()
        ->assertJsonCount(1, 'data');
});

test('áthelyezni csak a saját jegyzeteket lehet', function () {
    $target = Category::factory()->create(['max_notes' => 10]);
    $own = Note::factory()->for($this->user)->create();
    $other = Note::factory()->create();

    $this->actingAs($this->user, 'sanctum')
        ->postJson('/api/notes/move', [
            'category_id' => $target->id,
            'note_ids' => [$own->id, $other->id],
        ])
        ->assertForbidden();

    // Egyik sem került át
    expect($own->fresh()->category_id)->not->toBe($target->id);
});

test('a saját jegyzetek áthelyezhetők', function () {
    $target = Category::factory()->create(['max_notes' => 10]);
    $notes = Note::factory()->count(2)->for($this->user)->create();

    $this->actingAs($this->user, 'sanctum')
        ->postJson('/api/notes/move', [
            'category_id' => $target->id,
            'note_ids' => $notes->pluck('id')->all(),
        ])
        ->assertOk();

    expect($target->notes()->count())->toBe(2);
});

test('nem üres kategória nem törölhető: 409', function () {
    $admin = User::factory()->admin()->create();
    $category = Category::factory()->create();
    Note::factory()->for($category)->create();

    $this->actingAs($admin, 'sanctum')
        ->deleteJson("/api/categories/{$category->id}")
        ->assertStatus(409);
});

test('a statisztikát csak az admin látja', function () {
    $admin = User::factory()->admin()->create();

    $this->actingAs($this->user, 'sanctum')->getJson('/api/stats')->assertForbidden();
    $this->actingAs($admin, 'sanctum')->getJson('/api/stats')
        ->assertOk()
        ->assertJsonStructure(['data' => ['totals', 'notes_per_category', 'popular_tags']]);
});

test('a Query Builderes lista is csak a saját jegyzeteket adja', function () {
    Note::factory()->count(2)->for($this->user)->create();
    Note::factory()->count(3)->create();

    $this->actingAs($this->user, 'sanctum')
        ->getJson('/api/notes-qb')
        ->assertOk()
        ->assertJsonCount(2, 'data');
});
