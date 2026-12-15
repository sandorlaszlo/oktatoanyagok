<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    public function run(): void
    {
        // Sorrend: előbb azok a táblák, amelyekre a többi hivatkozik
        $this->call([
            UserSeeder::class,
            CategorySeeder::class,
            TagSeeder::class,
            NoteSeeder::class,
        ]);
    }
}
