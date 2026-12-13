<?php

use App\Models\Category;
use App\Models\Note;
use App\Models\User;

test('vendég nem érheti el a jegyzeteket', function () {
    $this->getJson('/api/notes')->assertStatus(401);
});

test('sima felhasználó nem hozhat létre kategóriát', function () {
    $user = User::factory()->create();

    $this->actingAs($user, 'sanctum')
        ->postJson('/api/categories', ['name' => 'Munka'])
        ->assertStatus(403);

    $this->assertDatabaseCount('categories', 0);
});

test('az új jegyzet a bejelentkezett felhasználóé lesz', function () {
    // Arrange: előkészítés
    $user = User::factory()->create();
    $other = User::factory()->create();
    $category = Category::factory()->create();

    // Act: a vizsgált kérés
    $response = $this->actingAs($user, 'sanctum')->postJson('/api/notes', [
        'category_id' => $category->id,
        'title' => 'Bevásárlás',
        'body' => 'Tej, kenyér',
        'user_id' => $other->id,
    ]);

    // Assert: az elvárt eredmény
    $response->assertStatus(201)
        ->assertJsonPath('data.user_id', $user->id);

    $this->assertDatabaseHas('notes', ['title' => 'Bevásárlás', 'user_id' => $user->id]);
});

test('a listában csak a saját jegyzetek vannak', function () {
    $user = User::factory()->create();
    Note::factory()->count(2)->for($user)->create();
    Note::factory()->count(3)->create();

    $this->actingAs($user, 'sanctum')
        ->getJson('/api/notes')
        ->assertOk()
        ->assertJsonCount(2, 'data');
});

test('más jegyzetét nem lehet megnézni, de az admin igen', function () {
    $user = User::factory()->create();
    $admin = User::factory()->admin()->create();
    $note = Note::factory()->create();

    $this->actingAs($user, 'sanctum')->getJson("/api/notes/{$note->id}")->assertForbidden();
    $this->actingAs($admin, 'sanctum')->getJson("/api/notes/{$note->id}")->assertOk();
});

test('hibás adatokra 422 jön', function () {
    $user = User::factory()->create();

    $this->actingAs($user, 'sanctum')
        ->postJson('/api/notes', ['title' => ''])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['category_id', 'title', 'body']);
});

test('kijelentkezés után a token nem működik', function () {
    $user = User::factory()->create();
    $token = $user->createToken('api-token')->plainTextToken;

    $this->withToken($token)->postJson('/api/logout')->assertNoContent();

    // A tesztben a már bejelentkezett felhasználót a Laravel megjegyzi, ezért ki kell "felejteni"
    $this->app['auth']->forgetGuards();

    $this->withToken($token)->getJson('/api/user')->assertUnauthorized();
});
