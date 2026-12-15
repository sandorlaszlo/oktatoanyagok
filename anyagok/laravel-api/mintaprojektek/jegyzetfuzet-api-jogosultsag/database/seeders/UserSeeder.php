<?php

namespace Database\Seeders;

use App\Models\User;
use Illuminate\Database\Seeder;

class UserSeeder extends Seeder
{
    /**
     * Run the database seeds.
     * Mindegyik felhasználó jelszava: password
     */
    public function run(): void
    {
        // Egy admin
        User::factory()->create([
            'name' => 'Admin',
            'email' => 'admin@example.com',
            'is_admin' => true,
        ]);

        // Egy ismert sima felhasználó (a .http fájlok ezzel jelentkeznek be)
        User::factory()->create([
            'name' => 'Test User',
            'email' => 'test@example.com',
        ]);

        // Néhány véletlen felhasználó
        User::factory()->count(5)->create();
    }
}
