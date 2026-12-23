<?php

use App\Models\User;

test('regisztráció után be is lépünk', function () {
    $this->post('/register', [
        'name' => 'Új Ubul', 'email' => 'ubul@example.com',
        'password' => 'titkos123', 'password_confirmation' => 'titkos123', 'is_admin' => 1,
    ])->assertRedirect(route('ideas.index'));

    $user = User::sole();
    $this->assertAuthenticatedAs($user);
    expect($user->is_admin)->toBeFalse()->and($user->password)->not->toBe('titkos123');
});

test('belépés jó és rossz jelszóval', function () {
    $user = User::factory()->create(['email' => 'anna@example.com']); // jelszó: password

    $this->from('/login')->post('/login', ['email' => 'anna@example.com', 'password' => 'rossz'])
        ->assertRedirect('/login')->assertSessionHasErrors(['email' => 'Hibás e-mail-cím vagy jelszó.']);
    $this->assertGuest();

    $this->post('/login', ['email' => 'anna@example.com', 'password' => 'password'])->assertRedirect(route('ideas.index'));
    $this->assertAuthenticatedAs($user);
});

test('belépés után oda jutunk, ahová indultunk', function () {
    User::factory()->create(['email' => 'anna@example.com']);

    $this->get('/ideas/create')->assertRedirect(route('login'));
    $this->post('/login', ['email' => 'anna@example.com', 'password' => 'password'])->assertRedirect(route('ideas.create'));
});

test('öt hibás próba után várni kell', function () {
    foreach (range(1, 5) as $i) {
        $this->post('/login', ['email' => 'x@example.com', 'password' => 'rossz'])->assertRedirect();
    }

    $this->post('/login', ['email' => 'x@example.com', 'password' => 'rossz'])->assertTooManyRequests();
});

test('kilépés', function () {
    $this->actingAs(User::factory()->create())->post('/logout')->assertRedirect(route('ideas.index'));
    $this->assertGuest();
});
