<?php

namespace Database\Seeders;

use App\Models\User;
use Illuminate\Database\Seeder;

class UserSeeder extends Seeder
{
    public function run(): void
    {
        $names = [
            'anna' => 'Kovács Anna', 'bence' => 'Szabó Bence', 'csilla' => 'Tóth Csilla',
            'david' => 'Nagy Dávid', 'emma' => 'Horváth Emma', 'feri' => 'Kiss Ferenc',
            'gabi' => 'Varga Gabriella', 'hanna' => 'Molnár Hanna', 'istvan' => 'Farkas István',
            'juli' => 'Balogh Júlia', 'karcsi' => 'Papp Károly', 'lili' => 'Takács Lili',
        ];

        // Mindenkinek "password" a jelszava (a UserFactory állítja be)
        foreach ($names as $login => $name) {
            User::factory()->create(['name' => $name, 'email' => "$login@example.com"]);
        }

        // Az is_admin nem kitölthető mező, a factory viszont megkerüli ezt a védelmet
        User::factory()->create(['name' => 'Admin Ági', 'email' => 'admin@example.com', 'is_admin' => true]);
    }
}
