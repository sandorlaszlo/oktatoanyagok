<?php

use App\Models\Category;
use App\Models\Note;
use App\Models\Tag;
use Illuminate\Support\Facades\DB;

test('seed works', function () {
    $this->seed();
    expect(Category::count())->toBe(6);
    expect(Tag::count())->toBe(8);
    Category::withCount('notes')->get()->each(fn ($c) => expect($c->notes_count)->toBeLessThan($c->max_notes));
    $n = Note::has('tags')->with('tags')->first();
    expect($n->tags->first()->pivot->created_at)->not->toBeNull();
});

test('category index with counts', function () {
    $c = Category::factory()->create(['name' => 'Munka', 'max_notes' => 2]);
    Note::factory()->count(2)->for($c)->create();
    $this->getJson('/api/categories')->assertOk()
        ->assertJsonPath('data.0.notes_count', 2)
        ->assertJsonPath('data.0.full', true)
        ->assertJsonMissingPath('data.0.notes');
});

test('category store default max_notes 201', function () {
    $this->postJson('/api/categories', ['name' => 'Kert'])->assertCreated()
        ->assertJsonPath('data.max_notes', 10)->assertJsonMissingPath('data.notes_count');
});

test('category store validation', function () {
    Category::factory()->create(['name' => 'Kert']);
    $this->postJson('/api/categories', ['name' => 'Kert', 'max_notes' => 0])->assertStatus(422)
        ->assertJsonValidationErrors(['name', 'max_notes'])
        ->assertJsonPath('errors.name.0', 'The name has already been taken.');
});

test('category update keeps own name', function () {
    $c = Category::factory()->create(['name' => 'Kert']);
    $this->patchJson("/api/categories/{$c->id}", ['name' => 'Kert', 'max_notes' => 3])->assertOk()->assertJsonPath('data.max_notes', 3);
});

test('category show with notes', function () {
    $c = Category::factory()->create();
    Note::factory()->count(2)->for($c)->create();
    $this->getJson("/api/categories/{$c->id}")->assertOk()->assertJsonCount(2, 'data.notes');
});

test('category delete 409 and 204', function () {
    $c = Category::factory()->create();
    Note::factory()->for($c)->create();
    $this->deleteJson("/api/categories/{$c->id}")->assertStatus(409)
        ->assertJson(['message' => 'The category cannot be deleted because it has notes.']);
    $e = Category::factory()->create();
    $this->deleteJson("/api/categories/{$e->id}")->assertNoContent();
    $this->assertDatabaseMissing('categories', ['id' => $e->id]);
});

test('404 json', function () {
    $this->getJson('/api/notes/9999')->assertNotFound()->assertExactJson(['message' => 'The requested resource was not found.']);
    $this->get('/api/notes/9999')->assertNotFound()->assertJson(['message' => 'The requested resource was not found.']);
});

test('note store 201 with tags', function () {
    $c = Category::factory()->create();
    $t = Tag::factory()->count(2)->create();
    $r = $this->postJson('/api/notes', ['category_id' => $c->id, 'title' => 'Bevásárlás', 'body' => 'Tej', 'tags' => $t->pluck('id')->all()]);
    $r->assertCreated()->assertJsonPath('data.is_pinned', false)->assertJsonCount(2, 'data.tags')
      ->assertJsonPath('data.category_name', $c->name);
    expect($r->json('data.created'))->toMatch('/^\d{4}-\d\d-\d\d \d\d:\d\d$/');
    $this->assertDatabaseCount('note_tag', 2);
});

test('note store validation', function () {
    $t = Tag::factory()->create();
    $r = $this->postJson('/api/notes', ['category_id' => 999, 'title' => str_repeat('a', 101), 'tags' => [$t->id, $t->id, 77]]);
    $r->assertStatus(422)->assertJsonValidationErrors(['category_id', 'title', 'body', 'tags.0', 'tags.1', 'tags.2']);
    $this->postJson('/api/notes', ['tags' => [1, 2, 3, 4, 5, 6]])->assertJsonPath('errors.tags.0', 'A note can have at most 5 tags.');
});

test('category full 422', function () {
    $c = Category::factory()->small()->create();
    Note::factory()->count(2)->for($c)->create();
    $r = $this->postJson('/api/notes', ['category_id' => $c->id, 'title' => 'X', 'body' => 'Y']);
    $r->assertStatus(422)->assertJsonPath('errors.category_id.0', 'The category is full (free places: 0).');
    $this->assertDatabaseCount('notes', 2);
});

test('note update patch and tags', function () {
    $note = Note::factory()->create();
    $t = Tag::factory()->create();
    $note->tags()->attach($t);
    $this->patchJson("/api/notes/{$note->id}", ['title' => 'Új cím'])->assertOk()->assertJsonCount(1, 'data.tags');
    expect($note->fresh()->title)->toBe('Új cím');
    $this->patchJson("/api/notes/{$note->id}", ['tags' => []])->assertOk()->assertJsonCount(0, 'data.tags');
    $full = Category::factory()->small()->create();
    Note::factory()->count(2)->for($full)->create();
    $this->patchJson("/api/notes/{$note->id}", ['category_id' => $full->id])->assertStatus(422);
});

test('note delete cascades pivot', function () {
    $note = Note::factory()->create();
    $note->tags()->attach(Tag::factory()->create());
    $this->deleteJson("/api/notes/{$note->id}")->assertNoContent();
    $this->assertDatabaseCount('note_tag', 0);
});

test('move transaction', function () {
    $from = Category::factory()->create();
    $to = Category::factory()->create(['max_notes' => 3]);
    Note::factory()->for($to)->create();
    $n = Note::factory()->count(3)->for($from)->create();
    $r = $this->postJson('/api/notes/move', ['category_id' => $to->id, 'note_ids' => $n->pluck('id')->all()]);
    $r->assertStatus(422)->assertJsonPath('errors.category_id.0', 'The category is full (free places: 2).');
    expect(Note::where('category_id', $to->id)->count())->toBe(1);
    $ok = $this->postJson('/api/notes/move', ['category_id' => $to->id, 'note_ids' => $n->take(2)->pluck('id')->all()]);
    $ok->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.category_id', $to->id);
});

test('filters', function () {
    $a = Category::factory()->create(); $b = Category::factory()->create();
    $tag = Tag::factory()->create(['name' => 'fontos']);
    Note::factory()->for($a)->create(['title' => 'Bevásárlólista', 'is_pinned' => true])->tags()->attach($tag);
    Note::factory()->for($a)->create(['title' => 'Edzésterv', 'is_pinned' => false]);
    Note::factory()->for($b)->create(['title' => 'Heti lista', 'is_pinned' => false]);
    $this->getJson("/api/notes?category_id={$a->id}")->assertJsonCount(2, 'data');
    $this->getJson('/api/notes?search=lista')->assertJsonCount(2, 'data');
    $this->getJson('/api/notes?pinned=1')->assertJsonCount(1, 'data');
    $this->getJson('/api/notes?tag=fontos')->assertJsonCount(1, 'data')->assertJsonPath('data.0.title', 'Bevásárlólista');
    $this->getJson('/api/notes?sort=title')->assertJsonPath('data.0.title', 'Bevásárlólista');
    $this->getJson('/api/notes?sort=-title')->assertJsonPath('data.0.title', 'Heti lista');
    $r = $this->getJson('/api/notes?search=lista&per_page=1');
    $r->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 2)->assertJsonPath('meta.last_page', 2);
    expect($r->json('links.next'))->toContain('search=lista')->toContain('per_page=1')->toContain('page=2');
    $this->getJson('/api/notes?sort=body&per_page=500&pinned=igen')->assertStatus(422)->assertJsonValidationErrors(['sort', 'per_page', 'pinned']);
});

test('n+1 query count', function () {
    Note::factory()->count(10)->create();
    DB::enableQueryLog();
    $this->getJson('/api/notes')->assertOk();
    $n = count(DB::getQueryLog());
    expect($n)->toBeLessThan(6);
});

test('category notes paginated', function () {
    $c = Category::factory()->create(['max_notes' => 20]);
    Note::factory()->count(12)->for($c)->create();
    $this->getJson("/api/categories/{$c->id}/notes")->assertOk()->assertJsonCount(10, 'data')->assertJsonPath('meta.total', 12);
});

test('tags', function () {
    $this->postJson('/api/tags', ['name' => 'sürgős'])->assertCreated();
    $this->getJson('/api/tags')->assertOk()->assertJsonPath('data.0.notes_count', 0);
});
