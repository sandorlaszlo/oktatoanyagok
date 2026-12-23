<?php

use App\Enums\IdeaStatus;
use App\Models\Idea;
use App\Models\User;

beforeEach(function () {
    $this->owner = User::factory()->create();
    $this->other = User::factory()->create();
    $this->admin = User::factory()->create(['is_admin' => true]);
    $this->idea = Idea::factory()->for($this->owner)->create(['status' => IdeaStatus::New]);
});

test('a vendég a belépéshez kerül', function (string $method, string $path) {
    $this->$method("/ideas/{$this->idea->id}$path")->assertRedirect(route('login'));
})->with([['get', '/edit'], ['delete', ''], ['post', '/vote'], ['post', '/comments'], ['patch', '/status']]);

test('szavazás és visszavonás', function () {
    $this->actingAs($this->other);

    $this->post(route('ideas.vote', $this->idea))->assertRedirect();
    expect($this->idea->voters()->count())->toBe(1);
    $this->get(route('ideas.show', $this->idea))->assertSee('Szavazat visszavonása');

    $this->post(route('ideas.vote', $this->idea));
    expect($this->idea->voters()->count())->toBe(0);
});

test('más ötletét nem lehet módosítani, a gomb sem látszik', function () {
    $this->actingAs($this->other)->get(route('ideas.edit', $this->idea))->assertForbidden()->assertSee('Ehhez nincs jogod');
    $this->get(route('ideas.show', $this->idea))->assertDontSee('Módosítás');
});

test('elbírált ötletet a beküldő sem módosíthat, de törölheti', function () {
    $this->idea->update(['title' => 'Marad']);
    $this->idea->forceFill(['status' => IdeaStatus::Planned])->save();

    $this->actingAs($this->owner)->get(route('ideas.edit', $this->idea))->assertForbidden();
    $this->delete(route('ideas.destroy', $this->idea))->assertRedirect();
    $this->assertModelMissing($this->idea);
});

test('állapotot csak admin állíthat', function () {
    $this->actingAs($this->owner)->patch(route('ideas.status', $this->idea), ['status' => 'done'])->assertForbidden();

    $this->actingAs($this->admin)->patch(route('ideas.status', $this->idea), ['status' => 'done'])
        ->assertSessionHas('success', 'Új állapot: elkészült.');
    expect($this->idea->refresh()->status)->toBe(IdeaStatus::Done);
});

test('hozzászólás a belépett felhasználó nevében', function () {
    $this->actingAs($this->other)
        ->post(route('ideas.comments.store', $this->idea), ['comment' => 'Támogatom!', 'user_id' => $this->owner->id]);

    expect($this->idea->comments()->sole())->body->toBe('Támogatom!')->user_id->toBe($this->other->id);
});
