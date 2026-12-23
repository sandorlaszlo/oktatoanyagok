<?php

namespace Database\Factories;

use App\Enums\IdeaStatus;
use App\Models\Category;
use App\Models\User;
use Illuminate\Database\Eloquent\Factories\Factory;

class IdeaFactory extends Factory
{
    public function definition(): array
    {
        return [
            'user_id' => User::factory(),
            'category_id' => Category::factory(),
            'title' => fake()->sentence(4),
            'body' => fake()->realText(200),
            'status' => fake()->randomElement(IdeaStatus::cases()),
        ];
    }
}
