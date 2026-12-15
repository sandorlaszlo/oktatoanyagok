<?php

namespace Database\Factories;

use App\Models\Category;
use App\Models\User;
use Illuminate\Database\Eloquent\Factories\Factory;

class NoteFactory extends Factory
{
    public function definition(): array
    {
        return [
            'category_id' => Category::factory(),
            // 7. rész: minden jegyzetnek van gazdája
            'user_id' => User::factory(),
            'title' => fake()->randomElement([
                'Bevásárlólista', 'Heti teendők', 'Születésnapi ötletek',
                'Olvasnivalók', 'Edzésterv', 'Nyaralás', 'Telefonszámok',
                'Projektötletek', 'Receptek hétvégére', 'Számlák',
            ]),
            'body' => fake()->realText(120),
            // Kb. minden ötödik jegyzet ki van tűzve
            'is_pinned' => fake()->boolean(20),
        ];
    }

    public function pinned(): static
    {
        return $this->state(fn () => ['is_pinned' => true]);
    }
}
