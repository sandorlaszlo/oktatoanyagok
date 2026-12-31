<?php

namespace Database\Seeders;

use App\Models\User;
use Illuminate\Database\Seeder;

class UserSeeder extends Seeder
{
    /**
     * Két felhasználó, mindkettő jelszava: password
     */
    public function run(): void
    {
        // Az is_admin nem fillable, ezért külön állítjuk be
        $admin = new User(['name' => 'Admin', 'email' => 'admin@example.com', 'password' => 'password']);
        $admin->is_admin = true;
        $admin->save();

        User::create(['name' => 'Teszt Elek', 'email' => 'test@example.com', 'password' => 'password']);
    }
}
