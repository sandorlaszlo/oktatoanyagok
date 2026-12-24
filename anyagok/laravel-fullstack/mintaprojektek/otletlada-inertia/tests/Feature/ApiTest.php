<?php

use App\Models\Idea;
use App\Models\User;
use Laravel\Sanctum\Sanctum;

test('az API ugyanazt a listát adja JSON-ban, mint az oldal', function () {
    Idea::factory()->count(7)->create();

    $api = $this->getJson('/api/ideas?sort=title')->assertOk()->assertJsonCount(5, 'data')->json('data');

    expect($this->get('/ideas?sort=title')->inertiaProps('ideas.data'))->toBe($api);
});

test('szavazni csak tokennel lehet', function () {
    $idea = Idea::factory()->create(['status' => 'new']);

    $this->postJson("/api/ideas/{$idea->id}/vote")->assertUnauthorized();

    Sanctum::actingAs(User::factory()->create());
    $this->postJson("/api/ideas/{$idea->id}/vote")->assertOk()->assertJson(['id' => $idea->id, 'votes' => 1, 'voted' => true]);
});

test('ugyanaz a szabály az API-n 422, a weben visszairányítás', function () {
    $idea = Idea::factory()->create(['status' => 'done']);
    Sanctum::actingAs(User::factory()->create());

    $this->postJson("/api/ideas/{$idea->id}/vote")->assertUnprocessable()->assertJsonValidationErrors('vote');
    $this->actingAs(User::factory()->create())->from('/ideas')->post("/ideas/{$idea->id}/vote")
        ->assertRedirect('/ideas')->assertSessionHasErrors('vote');
});

test('az API hibái is JSON-ban jönnek', function () {
    $this->getJson('/api/ideas/999')->assertNotFound()->assertJsonStructure(['message']);
    $this->get('/api/ideas/999')->assertNotFound()->assertHeader('content-type', 'application/json');
});

test('hasonló ötletek a cím szavai alapján', function () {
    Idea::factory()->create(['title' => 'Jobb wifi a könyvtárban']);
    Idea::factory()->create(['title' => 'Fedett biciklitároló']);
    $this->actingAs(User::factory()->create());

    $this->getJson('/ideas/similar?title=Csendes könyvtár')->assertOk()->assertJsonCount(1)->assertJsonPath('0.title', 'Jobb wifi a könyvtárban');
    $this->getJson('/ideas/similar?title=Új')->assertExactJson([]);
});
