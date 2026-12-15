<?php

namespace Database\Seeders;

use App\Models\Category;
use App\Models\Note;
use App\Models\Tag;
use App\Models\User;
use Illuminate\Database\Seeder;

class NoteSeeder extends Seeder
{
    public function run(): void
    {
        $tags = Tag::all();
        // A jegyzetek gazdái a sima felhasználók, sorban egymás után
        // (így a test@example.com is biztosan kap jegyzeteket)
        $users = User::where('is_admin', false)->orderBy('id')->get();

        foreach (Category::all() as $category) {
            // Minden kategóriába a limitnél kevesebb jegyzet kerül
            $count = rand(1, $category->max_notes - 1);

            $notes = Note::factory()->count($count)->for($category)
                ->sequence(fn ($sequence) => ['user_id' => $users[$sequence->index % $users->count()]->id])
                ->create();

            foreach ($notes as $note) {
                // 0–3 különböző címke a pivot táblába
                $note->tags()->attach($tags->random(rand(0, 3))->pluck('id'));
            }
        }
    }
}
