<?php

namespace Database\Seeders;

use App\Models\Category;
use App\Models\Note;
use App\Models\User;
use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    public function run(): void
    {
        $this->call(UserSeeder::class);
        Category::factory()->count(4)->create();
        Note::factory()->count(20)->recycle(Category::all())->recycle(User::where('is_admin', false)->get())->create();
    }
}
