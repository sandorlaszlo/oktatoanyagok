<?php

use App\Models\Category;
use App\Models\User;
use Illuminate\Auth\Notifications\ResetPassword;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Facades\Route;
use Illuminate\Support\Sleep;
use Laravel\Sanctum\Sanctum;

beforeEach(function () {
    $this->user = User::factory()->create(['email' => 'anna@example.com', 'password' => 'password']);
});

test('bejelentkezés: a 6. próbálkozás 429', function () {
    foreach (range(1, 5) as $i) {
        $this->postJson('/api/login', ['email' => 'anna@example.com', 'password' => 'wrong'])->assertStatus(401);
    }
    $r = $this->postJson('/api/login', ['email' => 'anna@example.com', 'password' => 'wrong']);
    $r->assertStatus(429)->assertHeader('Retry-After');

    // Másik e-mail-címmel még lehet próbálkozni
    $this->postJson('/api/login', ['email' => 'other@example.com', 'password' => 'wrong'])->assertStatus(401);

    // Egy perc múlva újra lehet
    $this->travel(61)->seconds();
    $this->postJson('/api/login', ['email' => 'anna@example.com', 'password' => 'password'])->assertOk();
});

test('api korlát fejlécek', function () {
    $r = $this->actingAs($this->user, 'sanctum')->getJson('/api/notes');
    $r->assertHeader('X-RateLimit-Limit', 60);
});

test('token lejárat', function () {
    $token = $this->postJson('/api/login', ['email' => 'anna@example.com', 'password' => 'password'])->json('token');
    $this->withToken($token)->getJson('/api/user')->assertOk();

    $this->travel(8)->days();
    $this->app['auth']->forgetGuards(); // a következő kérés újra ellenőrizze a tokent
    $r = $this->withToken($token)->getJson('/api/user');
    $r->assertStatus(401);
});

test('csak olvasó token', function () {
    $r = $this->actingAs($this->user, 'sanctum')->postJson('/api/tokens', ['name' => 'backup script', 'read_only' => true]);
    $r->assertCreated();
    $token = $r->json('token');
    $this->app['auth']->forgetGuards();

    $this->withToken($token)->getJson('/api/notes')->assertOk();
    $r2 = $this->withToken($token)->postJson('/api/notes', ['title' => 'X', 'body' => 'Y']);
    $r2->assertForbidden();

    $this->withToken($token)->getJson('/api/tokens')
        ->assertJsonPath('data.0.name', 'backup script')
        ->assertJsonPath('data.0.abilities', ['notes:read']);
});

test('Sanctum::actingAs jogosultságokkal', function () {
    Sanctum::actingAs($this->user, ['notes:read']);
    $this->postJson('/api/notes', ['title' => 'X', 'body' => 'Y'])->assertForbidden();

    Sanctum::actingAs($this->user, ['notes:read', 'notes:write']);
    $category = Category::factory()->create();
    $this->postJson('/api/notes', ['category_id' => $category->id, 'title' => 'Valid title', 'body' => 'Body text'])
        ->assertCreated();
});

test('más tokenjét nem lehet törölni', function () {
    $other = User::factory()->create();
    $t = $other->createToken('x')->accessToken;
    $this->actingAs($this->user, 'sanctum')->deleteJson("/api/tokens/{$t->id}")->assertNotFound();
});

test('CORS előzetes kérés', function () {
    $r = $this->call('OPTIONS', '/api/notes', [], [], [], [
        'HTTP_ORIGIN' => 'http://localhost:4200',
        'HTTP_ACCESS_CONTROL_REQUEST_METHOD' => 'POST',
        'HTTP_ACCESS_CONTROL_REQUEST_HEADERS' => 'authorization,content-type',
    ]);
    $r2 = $this->call('OPTIONS', '/api/notes', [], [], [], [
        'HTTP_ORIGIN' => 'https://evil.example',
        'HTTP_ACCESS_CONTROL_REQUEST_METHOD' => 'POST',
    ]);
    $this->getJson('/api/categories', ['Origin' => 'http://localhost:4200'])
        ->assertHeader('Access-Control-Expose-Headers', 'Retry-After, X-RateLimit-Remaining');
    expect($r->getStatusCode())->toBe(204);
    expect($r->headers->get('Access-Control-Allow-Origin'))->toBe('http://localhost:4200');
    // Idegen originnek sem a sajátját adja vissza, így a böngésző letiltja
    expect($r2->headers->get('Access-Control-Allow-Origin'))->not->toBe('https://evil.example');
});

test('biztonsági fejlécek', function () {
    $r = $this->getJson('/api/categories');
    $r->assertHeader('X-Content-Type-Options', 'nosniff')->assertHeader('X-Frame-Options', 'DENY')->assertHeader('Referrer-Policy', 'no-referrer');
});

test('jelszó-visszaállítás', function () {
    Notification::fake();
    Sleep::fake(); // a jelszó-visszaállítás szándékosan lassít (Timebox); a tesztben ne várjon
    $old = $this->user->createToken('old')->plainTextToken;

    $r = $this->postJson('/api/forgot-password', ['email' => 'anna@example.com']);
    $r->assertOk();
    $r0 = $this->postJson('/api/forgot-password', ['email' => 'nobody@example.com']);
    expect($r0->json())->toBe($r->json());

    $token = null;
    Notification::assertSentTo($this->user, ResetPassword::class, function ($n) use (&$token) {
        $token = $n->token;

        return true;
    });

    $bad = $this->postJson('/api/reset-password', ['token' => 'wrong', 'email' => 'anna@example.com', 'password' => 'newpassword', 'password_confirmation' => 'newpassword']);
    $bad->assertStatus(422);

    $this->postJson('/api/reset-password', ['token' => $token, 'email' => 'anna@example.com', 'password' => 'newpassword', 'password_confirmation' => 'newpassword'])
        ->assertOk()->assertJsonPath('message', 'Your password has been reset.');

    expect($this->user->tokens()->count())->toBe(0);
    $this->app['auth']->forgetGuards();
    $this->withToken($old)->getJson('/api/user')->assertStatus(401);
    $this->postJson('/api/login', ['email' => 'anna@example.com', 'password' => 'newpassword'])->assertOk();

    // a kód csak egyszer használható
    $this->postJson('/api/reset-password', ['token' => $token, 'email' => 'anna@example.com', 'password' => 'other1234', 'password_confirmation' => 'other1234'])
        ->assertStatus(422);
});

test('APP_DEBUG ki és be', function () {
    Route::get('/api/boom', fn () => throw new RuntimeException('Database password is secret123'));
    config(['app.debug' => false]);
    $r = $this->getJson('/api/boom');
    $r->assertStatus(500)->assertExactJson(['message' => 'Server Error']);
    config(['app.debug' => true]);
    $r = $this->getJson('/api/boom');
    expect($r->json('message'))->toBe('Database password is secret123');
});
