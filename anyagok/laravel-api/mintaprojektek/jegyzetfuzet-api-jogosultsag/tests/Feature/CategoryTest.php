<?php

use App\Models\Category;

test('a kategóriák listája bejelentkezés nélkül is elérhető', function () {
    Category::factory()->count(3)->create();

    $response = $this->getJson('/api/categories');

    $response->assertStatus(200)
        ->assertJsonCount(3, 'data')
        ->assertJsonStructure(['data' => [['id', 'name', 'notes_count']]]);
});
