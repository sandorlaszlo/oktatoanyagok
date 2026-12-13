<?php

use App\Models\User;

// Futtatás: php artisan test   (vagy: ./vendor/bin/pest)

test('regisztráció után a felhasználó tokent kap, és nem lehet admin', function () {
    $response = $this->postJson('/api/register', [
        'name' => 'Nagy Péter',
        'email' => 'peter@example.com',
        'password' => 'titkos123',
        'password_confirmation' => 'titkos123',
        // Hiába küldi el, nem lehet belőle admin (az is_admin nem fillable)
        'is_admin' => true,
    ]);

    $response->assertStatus(201)
        ->assertJsonStructure(['user' => ['id', 'name', 'email'], 'token'])
        ->assertJsonPath('user.is_admin', false);

    $this->assertDatabaseHas('users', [
        'email' => 'peter@example.com',
        'is_admin' => false,
    ]);
});

test('hibás jelszóval nem lehet bejelentkezni', function () {
    $user = User::factory()->create();

    $response = $this->postJson('/api/login', [
        'email' => $user->email,
        'password' => 'rossz-jelszo',
    ]);

    $response->assertStatus(401);
});
