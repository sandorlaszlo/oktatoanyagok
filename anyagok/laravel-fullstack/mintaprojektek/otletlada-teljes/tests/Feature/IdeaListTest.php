<?php

use App\Enums\IdeaStatus;
use App\Models\Category;
use App\Models\Idea;
use App\Models\User;

test('keresés a címben és a leírásban', function () {
    Idea::factory()->create(['title' => 'Jobb wifi', 'body' => 'Alig van térerő.']);
    Idea::factory()->create(['title' => 'Új padok', 'body' => 'A wifi mellé ülőhely is kell.']);
    Idea::factory()->create(['title' => 'Filmklub', 'body' => 'Kéthetente egy film.']);

    $this->get('/ideas?q=wifi')->assertSee('Jobb wifi')->assertSee('Új padok')->assertDontSee('Filmklub');
});

test('a szűrők együtt is működnek', function () {
    $category = Category::factory()->create();
    Idea::factory()->create(['title' => 'Ezt keressük', 'category_id' => $category->id, 'status' => IdeaStatus::Done]);
    Idea::factory()->create(['title' => 'Más állapot', 'category_id' => $category->id, 'status' => IdeaStatus::New]);
    Idea::factory()->create(['title' => 'Más kategória', 'status' => IdeaStatus::Done]);

    $this->get("/ideas?category={$category->id}&status=done")
        ->assertSee('Ezt keressük')->assertDontSee('Más állapot')->assertDontSee('Más kategória');
});

test('ismeretlen szűrőérték nem okoz hibát', function () {
    Idea::factory()->create(['title' => 'Megmarad']);

    $this->get('/ideas?status=nincsilyen&sort=password&category=abc')->assertOk()->assertSee('Megmarad');
});

test('a lapozó linkjei megőrzik a szűrőket', function () {
    Idea::factory(6)->for(User::factory())->create(['title' => 'Közös szó']);

    $this->get('/ideas?q=szó')->assertSee('q=sz%C3%B3&amp;page=2', escape: false)->assertSee('6 találat');
    $this->get('/ideas?q=szó&page=2')->assertViewHas('ideas', fn ($ideas) => $ideas->count() === 1);
});
