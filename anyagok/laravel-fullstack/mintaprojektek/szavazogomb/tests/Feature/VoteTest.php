<?php

use App\Models\Idea;
use Inertia\Testing\AssertableInertia as Assert;
use Livewire\Livewire;

beforeEach(function () {
    $this->idea = Idea::create(['title' => 'Próba', 'votes' => 5]);
});

test('a szerveren rajzolt oldalakban benne van az ötlet', function (string $url) {
    $this->get($url)->assertOk()->assertSee('Próba');
})->with(['/blade', '/alpine', '/livewire']);

test('Inertia: a HTML helyett az oldal adatait ellenőrizzük', function () {
    $this->get('/inertia')->assertOk()->assertInertia(
        fn (Assert $page) => $page->component('Ideas')->has('ideas', 1)->where('ideas.0.title', 'Próba')
    );
});

test('Blade és Inertia: mentés, majd átirányítás', function (string $page) {
    $this->from($page)->post("$page/{$this->idea->id}/vote")->assertRedirect($page);

    expect($this->idea->refresh()->votes)->toBe(6);
})->with(['/blade', '/inertia']);

test('Alpine.js és REST API: egy szám jön vissza', function (string $url) {
    $this->postJson("$url/{$this->idea->id}/vote")->assertExactJson(['votes' => 6]);
})->with(['/alpine', '/api/ideas']);

test('Livewire: a komponens metódusa növeli a szavazatot', function () {
    Livewire::test('vote-button', ['idea' => $this->idea])->call('vote')->assertSee('▲ 6');

    expect($this->idea->refresh()->votes)->toBe(6);
});
