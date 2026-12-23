<?php

use App\Models\Category;
use App\Models\Idea;
use App\Models\User;

beforeEach(function () {
    $this->user = User::factory()->create();
    $this->actingAs($this->user);
    $this->category = Category::factory()->create();
    $this->data = ['title' => 'Több pad az udvaron', 'category_id' => $this->category->id, 'body' => 'Szünetben kevés az ülőhely.'];
});

test('mentés után a részletek oldalára jutunk, üzenettel', function () {
    $response = $this->post('/ideas', $this->data);

    $idea = Idea::sole();
    $response->assertRedirect(route('ideas.show', $idea))->assertSessionHas('success');
    expect($idea->user_id)->toBe($this->user->id);
    $this->get(route('ideas.show', $idea))->assertSee('Az ötletet elmentettük.');
});

test('hibás adatnál vissza az űrlapra, a beírt szöveg megmarad', function () {
    $this->from('/ideas/create')->post('/ideas', [...$this->data, 'title' => 'Pad'])
        ->assertRedirect('/ideas/create')
        ->assertSessionHasErrors(['title' => 'A(z) cím legalább 5 karakter legyen.']);

    $this->get('/ideas/create')->assertSee('value="Pad"', escape: false);
    expect(Idea::count())->toBe(0);
});

test('a módosítás űrlapja a meglévő adatokkal nyílik meg', function () {
    $idea = Idea::factory()->for($this->user)->create(['title' => 'Régi cím', 'status' => 'new']);

    $this->get(route('ideas.edit', $idea))->assertSee('Régi cím');
    $this->put(route('ideas.update', $idea), $this->data)->assertRedirect(route('ideas.show', $idea));
    expect($idea->refresh()->title)->toBe('Több pad az udvaron');
});

test('törlés', function () {
    $idea = Idea::factory()->for($this->user)->create();

    $this->delete(route('ideas.destroy', $idea))->assertRedirect(route('ideas.index'));
    $this->assertModelMissing($idea);
});
