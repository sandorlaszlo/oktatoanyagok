<?php

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;

class CategoryFactory extends Factory
{
    public function definition(): array
    {
        return [
            // A név egy listából, ismétlődés nélkül
            'name' => fake()->unique()->randomElement([
                'Munka', 'Iskola', 'Otthon', 'Bevásárlás', 'Utazás',
                'Receptek', 'Ötletek', 'Sport', 'Könyvek', 'Filmek',
                'Kert', 'Pénzügyek',
            ]),
            'max_notes' => fake()->randomElement([5, 10, 20]),
        ];
    }

    // Állapot: kis kategória, amely hamar megtelik
    public function small(): static
    {
        return $this->state(fn () => ['max_notes' => 2]);
    }
}
