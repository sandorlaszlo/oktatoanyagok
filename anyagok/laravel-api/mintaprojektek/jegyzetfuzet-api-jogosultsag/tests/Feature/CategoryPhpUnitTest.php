<?php

namespace Tests\Feature;

use App\Models\Category;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Tests\TestCase;

class CategoryPhpUnitTest extends TestCase
{
    use RefreshDatabase;

    public function test_a_kategoriak_listaja_bejelentkezes_nelkul_is_elerheto(): void
    {
        Category::factory()->count(3)->create();

        $response = $this->getJson('/api/categories');

        $response->assertStatus(200)
            ->assertJsonCount(3, 'data')
            ->assertJsonStructure(['data' => [['id', 'name', 'notes_count']]]);
    }
}
