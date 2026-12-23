<?php

use App\Models\Comment;
use App\Models\Idea;
use App\Models\User;

test('a kezdőlap az ötletek listájára irányít', function () {
    $this->get('/')->assertRedirect('/ideas');
});

test('a lista a legtöbb szavazatot kapott ötlettel kezdődik', function () {
    $first = Idea::factory()->create(['title' => 'Kevés szavazat']);
    $second = Idea::factory()->create(['title' => 'Sok szavazat']);
    $second->voters()->attach(User::factory(3)->create()->pluck('id'));

    $this->get('/ideas')
        ->assertOk()
        ->assertViewIs('ideas.index')
        ->assertSeeInOrder(['Sok szavazat', 'Kevés szavazat']);
});

test('üres listánál üzenet jelenik meg', function () {
    $this->get('/ideas')->assertOk()->assertSee('Nincs a feltételeknek megfelelő ötlet.');
});

test('a részletek oldalán a hozzászólások is látszanak', function () {
    $idea = Idea::factory()->create();
    Comment::factory()->create(['idea_id' => $idea->id, 'body' => 'Támogatom!']);

    $this->get(route('ideas.show', $idea))->assertOk()->assertSee($idea->title)->assertSee('Támogatom!');
});

test('nem létező ötletnél a saját 404-es oldal jön', function () {
    $this->get('/ideas/999')->assertNotFound()->assertSee('Nincs ilyen oldal');
});

test('a címbe írt HTML szövegként jelenik meg', function () {
    $idea = Idea::factory()->create(['title' => 'Ingyen <b>kakaó</b>']);

    $this->get(route('ideas.show', $idea))
        ->assertSee('Ingyen <b>kakaó</b>') // az assertSee alapból ugyanúgy átalakítja, mint a {{ }}
        ->assertDontSee('Ingyen <b>kakaó</b>', escape: false);
});
