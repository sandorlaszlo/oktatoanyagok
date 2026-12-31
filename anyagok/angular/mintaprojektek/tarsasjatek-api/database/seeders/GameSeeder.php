<?php

namespace Database\Seeders;

use App\Models\Game;
use Illuminate\Database\Seeder;

class GameSeeder extends Seeder
{
    /**
     * Ugyanaz a 12 játék, mint a json-server db.json fájljában (12–15. rész).
     */
    public function run(): void
    {
        $games = [
            // név, kategória, min, max, perc, értékelés, címkék, kölcsönben, ár, vásárlás napja
            ['Catan', 'Stratégiai', 3, 4, 75, 4, ['kocka', 'kereskedés'], false, 14990, '2021-12-24'],
            ['Carcassonne', 'Családi', 2, 5, 40, 5, ['lapka', 'térképépítés'], false, 10990, '2020-07-10'],
            ['Dixit', 'Party', 3, 6, 30, 5, ['kártya', 'fantázia'], true, 11490, '2022-03-05'],
            ['Pandemic', 'Kooperatív', 2, 4, 45, 4, ['kártya', 'csapatmunka'], false, 13990, '2021-02-14'],
            ['Azul', 'Családi', 2, 4, 40, 4, ['lapka'], false, 12990, '2023-05-20'],
            ['Codenames', 'Party', 4, 8, 15, 3, ['szavak', 'csapatmunka'], false, 7990, '2022-11-11'],
            ['Splendor', 'Stratégiai', 2, 4, 30, 4, ['kártya', 'gyűjtögetés'], true, 12490, '2023-01-07'],
            ['Dobble', 'Kártyajáték', 2, 8, 10, 3, ['kártya', 'gyorsaság'], false, 4990, '2019-12-24'],
            ['Ticket to Ride', 'Családi', 2, 5, 60, 5, ['térképépítés', 'gyűjtögetés'], false, 15990, '2024-04-18'],
            ['7 Wonders', 'Stratégiai', 3, 7, 30, 4, ['kártya'], false, 17990, '2024-09-02'],
            ['Hanabi', 'Kooperatív', 2, 5, 25, 3, ['kártya', 'csapatmunka'], false, 3990, '2020-10-30'],
            ['Activity', 'Party', 3, 16, 60, 3, ['szavak', 'mutogatás'], false, 9990, '2018-12-24'],
        ];

        foreach ($games as [$name, $category, $min, $max, $time, $rating, $tags, $lent, $price, $date]) {
            Game::create([
                'name' => $name,
                'category' => $category,
                'min_players' => $min,
                'max_players' => $max,
                'play_time' => $time,
                'rating' => $rating,
                'tags' => $tags,
                'lent' => $lent,
                'price' => $price,
                'purchased_at' => $date,
            ]);
        }
    }
}
