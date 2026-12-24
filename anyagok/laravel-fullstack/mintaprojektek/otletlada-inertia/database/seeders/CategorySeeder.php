<?php

namespace Database\Seeders;

use App\Models\Category;
use Illuminate\Database\Seeder;

class CategorySeeder extends Seeder
{
    public function run(): void
    {
        foreach (['Épület', 'Étkezés', 'Programok', 'Tanulás', 'Informatika'] as $name) {
            Category::create(['name' => $name]);
        }
    }
}
