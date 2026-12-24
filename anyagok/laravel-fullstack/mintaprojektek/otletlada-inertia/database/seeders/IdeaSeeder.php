<?php

namespace Database\Seeders;

use App\Models\Category;
use App\Models\Idea;
use App\Models\User;
use Illuminate\Database\Seeder;

class IdeaSeeder extends Seeder
{
    public function run(): void
    {
        $users = User::where('is_admin', false)->orderBy('id')->get();
        $categories = Category::pluck('id', 'name');

        // [kategória, cím, leírás, állapot, szavazatok, hány napja küldték be, hozzászólások]
        $ideas = [
            ['Épület', 'Fedett biciklitároló', 'A mostani tárolóba kevés kerékpár fér, és esőben minden elázik. Egy fedett, zárható tároló sokat segítene a bringával járóknak.', 'planned', 11, 41, [
                'Nagyon kellene, tavaly kétszer is elázott a nyereg.',
                'Kamera is legyen fölötte!',
                'Az udvar hátsó részén elférne.',
            ]],
            ['Étkezés', 'Vegetáriánus szendvics a büfében', 'Legyen minden nap legalább egyféle húsmentes szendvics.', 'done', 8, 60, [
                'Megvan, köszönjük! A padlizsánkrémes a legjobb.',
            ]],
            ['Tanulás', 'Csendes tanulószoba', 'A lyukasórákban jó lenne egy terem, ahol nem lehet hangoskodni, és van konnektor az asztaloknál.', 'reviewing', 9, 18, [
                'A 114-es terem délután mindig üres.',
                'Szívesen vállalok felügyeletet kedden.',
            ]],
            ['Informatika', 'Jobb wifi a könyvtárban', 'A hátsó asztaloknál alig van térerő, a letöltések folyton megszakadnak.', 'new', 7, 6, []],
            ['Programok', 'Társasjáték-délután havonta', 'Minden hónap utolsó péntekén közös játék az aulában. Mindenki hozhat társast.', 'done', 10, 75, [
                'Az első alkalmon harmincan voltunk.',
                'Lehetne kéthetente is?',
            ]],
            ['Épület', 'Növények a folyosókra', 'Pár nagy cserepes növénytől barátságosabbak lennének a folyosók. A locsolást beosztjuk.', 'new', 4, 3, []],
            // A címben HTML-kód van: így látszik, hogy a {{ }} ártalmatlanítja
            ['Étkezés', 'Ingyen <b>kakaó</b> minden reggel', 'Aki korán jön, annak jár.', 'rejected', 6, 25, [
                'Jó próbálkozás. :)',
            ]],
            ['Épület', 'Szelektív kukák minden emeleten', 'Most csak a földszinten van szelektív gyűjtő, ezért fent minden egybe kerül.', 'planned', 5, 30, []],
            ['Informatika', 'Órarend-kijelző az aulában', 'Egy képernyőn látszódjanak a napi helyettesítések és a teremcserék.', 'reviewing', 12, 12, [
                'Ezt akár mi is megírhatnánk szakmai gyakorlaton!',
                'Egy régi monitor és egy Raspberry Pi elég hozzá.',
                'A helyettesítéseket honnan venné?',
                'Van hozzá JSON, megkérdezem.',
            ]],
            ['Programok', 'Iskolai filmklub', 'Kéthetente egy film, utána beszélgetés. A filmet szavazással választanánk.', 'new', 3, 1, []],
        ];

        foreach ($ideas as $i => [$category, $title, $body, $status, $votes, $daysAgo, $comments]) {
            $created = now()->subDays($daysAgo)->setTime(8 + $i, 15);

            $idea = Idea::factory()->create([
                'user_id' => $users[$i]->id,
                'category_id' => $categories[$category],
                'title' => $title,
                'body' => $body,
                'status' => $status,
                'created_at' => $created,
            ]);

            // Az első $votes felhasználó szavaz rá
            $idea->voters()->attach($users->take($votes)->pluck('id'));

            foreach ($comments as $j => $text) {
                $idea->comments()->forceCreate([
                    'user_id' => $users[($i + $j + 1) % $users->count()]->id,
                    'body' => $text,
                    'created_at' => $created->copy()->addHours(5 * ($j + 1)),
                ]);
            }
        }
    }
}
