# Társasjáték API (Laravel backend, 16. rész)

Az Angular jegyzetsorozat 16. részének backendje. A 12–15. rész json-serverét váltja: ugyanazokat a végpontokat adja, de valódi adatbázissal és szerveroldali validálással. Az Angular oldal a `tarsasjatek-minta-19` projektben van.

Laravel 13 · SQLite · API Resource · Form Request

## Végpontok

| Metódus | Cím | Válasz |
|---|---|---|
| GET | `/api/games` | 200, `{ "data": [ … ] }`, név szerint rendezve |
| GET | `/api/games?name=cat` | a nevében „cat” van (kis- és nagybetű nem számít) |
| GET | `/api/games?category=Party` | csak ez a kategória |
| GET | `/api/games/{id}` | 200, `{ "data": { … } }`, vagy 404 |
| POST | `/api/games` | 201 és a mentett játék, vagy 422 |
| PUT | `/api/games/{id}` | 200, minden mező kötelező |
| PATCH | `/api/games/{id}` | 200, csak a küldött mezők (pl. `{ "lent": true }`) |
| DELETE | `/api/games/{id}` | 204 |

A JSON kulcsok camelCase-ek (`minPlayers`, `purchasedAt`), mert az Angular `BoardGame` interfésze ilyen. Az adatbázis oszlopai snake_case-ek; az átalakítás a `GameResource`-ban (kimenet) és a `GameRequest::gameData()`-ban (bemenet) van.

## Fájlok

| Fájl | Mit csinál? |
|---|---|
| `database/migrations/…_create_games_table.php` | a `games` tábla |
| `app/Models/Game.php` | modell, a `tags` JSON-ként tárolt tömb |
| `app/Http/Resources/GameResource.php` | a válasz alakja |
| `app/Http/Requests/GameRequest.php` | validálás magyar üzenetekkel, POST/PUT/PATCH |
| `app/Http/Controllers/GameController.php` | a végpontok |
| `database/seeders/GameSeeder.php` | ugyanaz a 12 játék, mint a json-server `db.json`-jában |

## Indítás

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
php artisan serve           # http://localhost:8000
```

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.

Az Angular alkalmazás (`npm start`, http://localhost:4200) egy másik címről kéri az adatokat. A Laravel alapbeállítása az `api/*` útvonalakon minden címről engedi a kéréseket (CORS), ezért ehhez nem kell semmit beállítani.

## Kipróbálás

`api.http` – a végpontok a VS Code REST Client bővítményhez.
