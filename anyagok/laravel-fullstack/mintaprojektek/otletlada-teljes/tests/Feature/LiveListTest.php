<?php

use App\Models\Idea;
use App\Models\User;
use Livewire\Livewire;

test('a kereső gépelés közben szűr', function () {
    Idea::factory()->create(['title' => 'Jobb wifi']);
    Idea::factory()->create(['title' => 'Filmklub']);

    Livewire::test('idea-list')->assertSee('Filmklub')
        ->set('q', 'wifi')->assertSee('Jobb wifi')->assertDontSee('Filmklub');
});

test('szűréskor visszaugrik az első oldalra', function () {
    Idea::factory(6)->for(User::factory())->create();
    Idea::factory()->create(['title' => 'Egyetlen']);

    Livewire::test('idea-list')->call('gotoPage', 2)->set('q', 'Egyetlen')->assertSee('Egyetlen');
});

test('szavazás belépve és vendégként', function () {
    $idea = Idea::factory()->create();

    Livewire::test('idea-list')->call('vote', $idea->id)->assertRedirect(route('login'));
    expect($idea->voters()->count())->toBe(0);

    Livewire::actingAs(User::factory()->create())->test('idea-list')->call('vote', $idea->id)->assertSee('▲ 1');
    expect($idea->voters()->count())->toBe(1);
});
