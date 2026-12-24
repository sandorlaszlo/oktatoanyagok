<?php

use App\Models\Idea;
use App\Models\User;
use Inertia\Testing\AssertableInertia as Assert;

test('minden oldal megkapja a belépett felhasználót, de csak a szükséges mezőket', function () {
    $this->get('/about')->assertInertia(fn (Assert $page) => $page->component('About')->where('auth.user', null));

    $user = User::factory()->create();
    $this->actingAs($user)->get('/about')->assertInertia(fn (Assert $page) => $page
        ->where('auth.user', ['id' => $user->id, 'name' => $user->name, 'is_admin' => false])
    );
});

test('a jogosultságok a felhasználótól függnek', function () {
    $idea = Idea::factory()->create(['status' => 'new']);
    $can = fn (?User $user) => ($user ? $this->actingAs($user) : $this)->get("/ideas/{$idea->id}")->inertiaProps('idea.can');

    expect($can(null))->toBe(['vote' => false, 'update' => false, 'delete' => false, 'changeStatus' => false])
        ->and($can($idea->user))->toBe(['vote' => true, 'update' => true, 'delete' => true, 'changeStatus' => false])
        ->and($can(User::factory()->create(['is_admin' => true])))->toBe(['vote' => true, 'update' => false, 'delete' => true, 'changeStatus' => true]);
});

test('szavazás és visszavonás', function () {
    $idea = Idea::factory()->create(['status' => 'new']);
    $this->actingAs(User::factory()->create());

    $this->post("/ideas/{$idea->id}/vote")->assertRedirect();
    $this->get("/ideas/{$idea->id}")->assertInertia(fn (Assert $page) => $page->where('idea.votes', 1)->where('idea.voted', true));

    $this->post("/ideas/{$idea->id}/vote");
    $this->get("/ideas/{$idea->id}")->assertInertia(fn (Assert $page) => $page->where('idea.votes', 0)->where('idea.voted', false));
});

test('törölni csak a beküldő és az admin tud', function () {
    $idea = Idea::factory()->create();

    $this->actingAs(User::factory()->create())->delete("/ideas/{$idea->id}")->assertForbidden();
    $this->actingAs($idea->user)->delete("/ideas/{$idea->id}")
        ->assertRedirect('/ideas')->assertInertiaFlash('success', 'Az ötletet töröltük.');
    $this->assertModelMissing($idea);
});

test('belépés és kilépés üzenettel', function () {
    $user = User::factory()->create();

    $this->post('/login', ['email' => $user->email, 'password' => 'rossz'])->assertSessionHasErrors('email');
    $this->post('/login', ['email' => $user->email, 'password' => 'password'])->assertInertiaFlash('success', "Szia, {$user->name}!");
    $this->post('/logout')->assertRedirect('/ideas')->assertInertiaFlash('success', 'Kiléptél.');
    $this->assertGuest();
});
