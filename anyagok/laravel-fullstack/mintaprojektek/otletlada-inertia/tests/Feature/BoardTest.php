<?php

use App\Models\Idea;
use App\Models\User;
use Inertia\Testing\AssertableInertia as Assert;

test('a táblát csak admin látja', function () {
    Idea::factory()->count(6)->create();

    $this->get('/board')->assertRedirect('/login');
    $this->actingAs(User::factory()->create())->get('/board')->assertForbidden();
    $this->actingAs(User::factory()->create(['is_admin' => true]))->get('/board')
        ->assertInertia(fn (Assert $page) => $page->component('Board')->has('ideas', 6));
});

test('lezárt ötletre nem lehet szavazni', function (string $status) {
    $idea = Idea::factory()->create(['status' => $status]);

    $this->actingAs(User::factory()->create())->post("/ideas/{$idea->id}/vote")
        ->assertSessionHasErrors(['vote' => 'Lezárt ötletre már nem lehet szavazni.']);
    expect($idea->voters()->count())->toBe(0);
})->with(['done', 'rejected']);
