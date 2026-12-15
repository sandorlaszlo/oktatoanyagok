<?php

use App\Models\Category;
use App\Models\Note;
use App\Models\User;
use Illuminate\Database\Eloquent\MassAssignmentException;
use Illuminate\Database\Eloquent\MissingAttributeException;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\LazyLoadingViolationException;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;

beforeEach(function () {
    $this->user = User::factory()->create();
});

test('N+1: lazy loading szigorú módban hiba', function () {
    Note::factory()->count(3)->for($this->user)->create();
    $notes = Note::all();
    expect(fn () => $notes->first()->category)
        ->toThrow(LazyLoadingViolationException::class, 'Attempted to lazy load [category]');
});

test('N+1: lekérdezések száma', function () {
    Note::factory()->count(10)->for($this->user)->create();

    Model::preventLazyLoading(false); // csak a bemutatáshoz kapcsoljuk ki
    DB::enableQueryLog();
    foreach (Note::all() as $note) {
        $note->category->name;
    }
    $lazy = count(DB::getQueryLog());

    DB::flushQueryLog();
    foreach (Note::with('category')->get() as $note) {
        $note->category->name;
    }
    $eager = count(DB::getQueryLog());
    expect($lazy)->toBe(11)->and($eager)->toBe(2);
});

// pinned: elgépelés, az oszlop neve is_pinned
test('nem létező attribútum', function () {
    Note::factory()->for($this->user)->create();
    expect(fn () => Note::first()->pinned)
        ->toThrow(MissingAttributeException::class, 'The attribute [pinned] either does not exist');
    expect(fn () => Note::select('id', 'title')->first()->body)
        ->toThrow(MissingAttributeException::class, 'The attribute [body] either does not exist');
});

test('nem fillable mező', function () {
    $cat = Category::factory()->create();
    expect(fn () => Note::create([
        'user_id' => $this->user->id, 'category_id' => $cat->id, 'title' => 'A', 'body' => 'B', 'pinned' => true,
    ]))->toThrow(MassAssignmentException::class, 'Add fillable property [pinned]');
    expect(Note::count())->toBe(0);
});

test('gyorsítótár: második kérés nem kérdez az adatbázisból', function () {
    Category::factory()->count(3)->create();
    DB::enableQueryLog();
    $this->getJson('/api/categories')->assertOk()->assertJsonCount(3, 'data');
    $first = count(DB::getQueryLog());
    DB::flushQueryLog();
    $this->getJson('/api/categories')->assertOk()->assertJsonCount(3, 'data');
    $second = count(DB::getQueryLog());
    expect($second)->toBeLessThan($first);

    // új kategória után a lista frissül
    $admin = User::factory()->create(['is_admin' => true]);
    $this->actingAs($admin, 'sanctum')->postJson('/api/categories', ['name' => 'Work'])->assertCreated();
    $this->getJson('/api/categories')->assertJsonCount(4, 'data');
});

test('soft delete: kuka, visszaállítás', function () {
    $note = Note::factory()->for($this->user)->create();
    $this->actingAs($this->user, 'sanctum')->deleteJson("/api/notes/{$note->id}")->assertNoContent();
    $this->assertSoftDeleted($note);
    $this->actingAs($this->user, 'sanctum')->getJson('/api/notes')->assertJsonCount(0, 'data');
    $this->actingAs($this->user, 'sanctum')->getJson("/api/notes/{$note->id}")->assertNotFound();
    $t = $this->actingAs($this->user, 'sanctum')->getJson('/api/trash');
    $t->assertJsonCount(1, 'data');

    $this->actingAs($this->user, 'sanctum')->postJson("/api/trash/{$note->id}/restore")->assertOk();
    $this->actingAs($this->user, 'sanctum')->getJson("/api/notes/{$note->id}")->assertOk();
    $this->assertNotSoftDeleted($note);

    // más nem állíthatja vissza
    $note->delete();
    $other = User::factory()->create();
    $this->app['auth']->forgetGuards();
    $this->actingAs($other, 'sanctum')->postJson("/api/trash/{$note->id}/restore")->assertForbidden();
});

test('kategória törlése, ha csak a kukában van jegyzete', function () {
    $admin = User::factory()->create(['is_admin' => true]);
    $cat = Category::factory()->create();
    Note::factory()->for($admin)->for($cat)->create()->delete();
    $r = $this->actingAs($admin, 'sanctum')->deleteJson("/api/categories/{$cat->id}");
    $r->assertStatus(409);
});

test('régi kukás jegyzetek végleges törlése', function () {
    $old = Note::factory()->for($this->user)->create();
    $old->delete();
    $this->travel(31)->days();
    $new = Note::factory()->for($this->user)->create();
    $new->delete();

    Artisan::call('model:prune');
    expect(Note::withTrashed()->count())->toBe(1);
    expect(Note::withTrashed()->first()->id)->toBe($new->id);
});

test('lassú lekérdezés naplózása', function () {
    config(['database.slow_query_ms' => 0]); // minden lekérdezés "lassú"
    Log::spy();
    Note::count();
    Log::shouldHaveReceived('warning')->withArgs(fn ($msg, $ctx) => $msg === 'Slow query' && str_contains($ctx['sql'], 'count'));
});

test('teli kategóriába a kukából sem lehet visszaállítani', function () {
    $category = Category::factory()->small()->create(); // max_notes = 2
    $trashed = Note::factory()->for($this->user)->for($category)->create();
    $trashed->delete();
    // A kukás jegyzet nem foglal helyet, így a kategória újra megtelhet
    Note::factory()->count(2)->for($this->user)->for($category)->create();

    $this->actingAs($this->user, 'sanctum')
        ->postJson("/api/trash/{$trashed->id}/restore")
        ->assertStatus(422)
        ->assertJsonValidationErrors(['category_id']);

    $this->assertSoftDeleted('notes', ['id' => $trashed->id]);
});

test('a Query Builderes lekérdezések kihagyják a kukát', function () {
    $admin = User::factory()->admin()->create();
    Note::factory()->count(2)->for($this->user)->create();
    Note::factory()->for($this->user)->create()->delete();

    $this->actingAs($admin, 'sanctum')->getJson('/api/stats')
        ->assertJsonPath('data.totals.notes', 2);
    $this->actingAs($this->user, 'sanctum')->getJson('/api/notes-qb')
        ->assertJsonCount(2, 'data');
});
