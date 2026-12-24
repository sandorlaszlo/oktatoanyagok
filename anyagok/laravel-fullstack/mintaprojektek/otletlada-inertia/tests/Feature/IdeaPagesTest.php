<?php

use App\Models\Comment;
use App\Models\Idea;
use Inertia\Testing\AssertableInertia as Assert;

test('a lista az ideas/Index oldalt adja, a legtöbb szavazattal elöl', function () {
    Idea::factory()->create(['title' => 'Kevés szavazat']);
    $popular = Idea::factory()->create(['title' => 'Sok szavazat']);
    $popular->voters()->attach($popular->user_id);

    $this->get('/ideas')->assertInertia(fn (Assert $page) => $page
        ->component('ideas/Index')
        ->has('ideas.data', 2)
        ->where('ideas.data.0.title', 'Sok szavazat')
        ->where('ideas.data.0.votes', 1)
    );
});

test('a részletek oldalán ott vannak a hozzászólások', function () {
    $idea = Idea::factory()->has(Comment::factory()->count(2))->create();

    $this->get("/ideas/{$idea->id}")->assertInertia(fn (Assert $page) => $page
        ->component('ideas/Show')
        ->where('idea.title', $idea->title)
        ->has('idea.comments', 2)
    );
});

test('e-mail-cím nem jut el a böngészőbe', function () {
    $idea = Idea::factory()->has(Comment::factory())->create();

    $this->get('/ideas')->assertDontSee($idea->user->email);
    $this->get("/ideas/{$idea->id}")->assertDontSee($idea->user->email);
});
