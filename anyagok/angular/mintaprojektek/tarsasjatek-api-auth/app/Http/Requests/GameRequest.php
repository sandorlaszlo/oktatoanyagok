<?php

namespace App\Http\Requests;

use Illuminate\Contracts\Validation\ValidationRule;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

// Egy Request a felvételhez (POST), a teljes módosításhoz (PUT) és a részlegeshez (PATCH).
// A kulcsok camelCase-ek, mert az Angular így küldi; a gameData() alakítja oszlopnevekké.
class GameRequest extends FormRequest
{
    // JSON kulcs => adatbázis oszlop
    private const COLUMNS = [
        'name' => 'name',
        'category' => 'category',
        'minPlayers' => 'min_players',
        'maxPlayers' => 'max_players',
        'playTime' => 'play_time',
        'rating' => 'rating',
        'tags' => 'tags',
        'lent' => 'lent',
        'price' => 'price',
        'purchasedAt' => 'purchased_at',
    ];

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, ValidationRule|array<mixed>|string>
     */
    public function rules(): array
    {
        // PATCH-nél csak a küldött mezőket ellenőrzi (pl. { "lent": true })
        $patch = $this->isMethod('patch');
        $required = $patch ? 'sometimes' : 'required';
        // Módosításkor a saját neve nem számít foglaltnak
        $game = $this->route('game');

        return [
            'name' => [$required, 'string', 'min:2', 'max:40', Rule::unique('games', 'name')->ignore($game)],
            'category' => [$required, 'string', 'max:40'],
            'minPlayers' => [$required, 'integer', 'between:1,20'],
            'maxPlayers' => [$required, 'integer', 'between:1,20', 'gte:minPlayers'],
            'playTime' => [$required, 'integer', 'between:5,600'],
            'rating' => [$required, 'integer', 'between:1,5'],
            // Az üres tömb a required szabálynak hiba lenne, ezért present: a kulcs legyen ott
            'tags' => [$patch ? 'sometimes' : 'present', 'array', 'max:3'],
            'tags.*' => ['string', 'max:30'],
            'lent' => ['sometimes', 'boolean'],
            'price' => [$required, 'integer', 'min:0'],
            // Ezt a szabályt csak a szerver ellenőrzi: a jövőbeli dátumot az Angular űrlap átengedi
            'purchasedAt' => [$required, 'date_format:Y-m-d', 'before_or_equal:today'],
        ];
    }

    // Magyar hibaüzenetek: ezeket az Angular űrlap a mezők alatt mutatja
    public function messages(): array
    {
        return [
            'name.required' => 'A név megadása kötelező.',
            'name.min' => 'A név legalább 2 karakter legyen.',
            'name.max' => 'A név legfeljebb 40 karakter lehet.',
            'name.unique' => 'Ilyen nevű játék már van a gyűjteményben.',
            'category.required' => 'Válassz kategóriát.',
            'minPlayers.*' => '1 és 20 közötti számot adj meg.',
            'maxPlayers.gte' => 'A maximum nem lehet kisebb a minimumnál.',
            'maxPlayers.*' => '1 és 20 közötti számot adj meg.',
            'playTime.*' => '5 és 600 közötti számot adj meg.',
            'rating.*' => 'Az értékelés 1 és 5 közötti egész szám.',
            'tags.max' => 'Legfeljebb 3 címke választható.',
            'price.*' => 'Adj meg egy 0 vagy nagyobb összeget.',
            'purchasedAt.before_or_equal' => 'A vásárlás napja nem lehet a jövőben.',
            'purchasedAt.*' => 'Add meg a vásárlás napját (ÉÉÉÉ-HH-NN).',
        ];
    }

    // A validált adatok az adatbázis oszlopneveivel
    public function gameData(): array
    {
        $data = [];
        foreach ($this->validated() as $key => $value) {
            $data[self::COLUMNS[$key]] = $value;
        }

        return $data;
    }
}
