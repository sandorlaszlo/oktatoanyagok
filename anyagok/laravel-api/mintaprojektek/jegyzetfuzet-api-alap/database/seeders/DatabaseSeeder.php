<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    public function run(): void
    {
        // Sorrend: előbb azok a táblák, amelyekre a többi hivatkozik
        $this->call([
            CategorySeeder::class,
            TagSeeder::class,
            NoteSeeder::class,
        ]);
    }
}
