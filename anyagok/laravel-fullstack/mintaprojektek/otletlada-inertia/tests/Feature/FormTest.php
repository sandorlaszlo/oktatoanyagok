<?php

use App\Enums\IdeaStatus;
use App\Models\Category;
use App\Models\Idea;
use App\Models\User;
use Inertia\Testing\AssertableInertia as Assert;

beforeEach(function () {
    $this->user = User::factory()->create();
    $this->category = Category::factory()->create();
    $this->data = ['title' => 'Több pad az udvarra', 'body' => 'A nagyszünetben nincs hová leülni.', 'category_id' => $this->category->id];
});

test('a vendég a belépéshez kerül, belépés után pedig oda, ahová indult', function () {
    $this->get('/ideas/create')->assertRedirect('/login');
    $this->get('/login')->assertInertia(fn (Assert $page) => $page->component('auth/Login'));
    $this->post('/login', ['email' => $this->user->email, 'password' => 'password'])->assertRedirect('/ideas/create');
});

test('új ötlet a belépett felhasználó nevében', function () {
    $this->actingAs($this->user)->get('/ideas/create')->assertInertia(fn (Assert $page) => $page
        ->component('ideas/Create')
        ->has('categories', 1)
        ->has('categories.0', fn (Assert $page) => $page->hasAll('id', 'name'))
    );

    $this->post('/ideas', [...$this->data, 'user_id' => 999, 'status' => 'done'])->assertRedirect('/ideas/1');
    expect(Idea::sole())->user_id->toBe($this->user->id)->status->toBe(IdeaStatus::New);
});

test('hibás adatnál visszajutunk az űrlapra, a hibák az errors propban vannak', function () {
    $this->actingAs($this->user)->from('/ideas/create')->followingRedirects()
        ->post('/ideas', [...$this->data, 'title' => 'Pad'])
        ->assertInertia(fn (Assert $page) => $page
            ->component('ideas/Create')
            ->where('errors.title', 'A(z) cím legalább 5 karakter legyen.')
            ->missing('errors.body')
        );
    expect(Idea::count())->toBe(0);
});

test('módosítani csak a beküldő tud, és csak elbírálás előtt', function () {
    $idea = Idea::factory()->for($this->user)->create(['status' => 'new']);

    $this->actingAs(User::factory()->create())->get("/ideas/{$idea->id}/edit")
        ->assertForbidden()
        ->assertInertia(fn (Assert $page) => $page->component('ErrorPage')->where('status', 403));

    $this->actingAs($this->user)->put("/ideas/{$idea->id}", $this->data)->assertRedirect("/ideas/{$idea->id}");
    expect($idea->refresh()->title)->toBe('Több pad az udvarra');

    $idea->forceFill(['status' => 'planned'])->save();
    $this->put("/ideas/{$idea->id}", $this->data)->assertForbidden();
});

test('hozzászólás és állapotváltás', function () {
    $idea = Idea::factory()->create(['status' => 'new']);

    $this->actingAs($this->user)->post("/ideas/{$idea->id}/comments", ['comment' => 'Támogatom!'])
        ->assertInertiaFlash('success', 'A hozzászólást elmentettük.');
    expect($idea->comments()->sole()->user_id)->toBe($this->user->id);

    $this->patch("/ideas/{$idea->id}/status", ['status' => 'done'])->assertForbidden();
    $this->actingAs(User::factory()->create(['is_admin' => true]))->patch("/ideas/{$idea->id}/status", ['status' => 'done'])
        ->assertInertiaFlash('success', 'Új állapot: elkészült.');
});

test('regisztráció', function () {
    $this->post('/register', [
        'name' => 'Új Ubul', 'email' => 'ubul@example.com', 'is_admin' => 1,
        'password' => 'titkos123', 'password_confirmation' => 'titkos123',
    ])->assertRedirect('/ideas');

    $this->assertAuthenticated();
    expect(User::firstWhere('email', 'ubul@example.com')->is_admin)->toBeFalse();
});

test('ismeretlen cím: 404-es Vue-oldal', function () {
    $this->get('/nincs-ilyen')->assertNotFound()->assertInertia(fn (Assert $page) => $page->component('ErrorPage')->where('status', 404));
});
