<?php

namespace Database\Seeders;

use App\Models\Category;
use Illuminate\Database\Seeder;

class CategorySeeder extends Seeder
{
    public function run(): void
    {
        Category::factory()->count(5)->create();
        // Egy kis kategória a limit kipróbálásához
        Category::factory()->small()->create(['name' => 'Kicsi']);
    }
}
