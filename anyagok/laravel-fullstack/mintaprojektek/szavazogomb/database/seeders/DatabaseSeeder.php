<?php

namespace Database\Seeders;

use App\Models\Idea;
use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    public function run(): void
    {
        Idea::create(['title' => 'Fedett biciklitároló', 'votes' => 11]);
        Idea::create(['title' => 'Csendes tanulószoba', 'votes' => 9]);
        Idea::create(['title' => 'Jobb wifi a könyvtárban', 'votes' => 7]);
    }
}
