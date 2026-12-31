# Társasjáték API bejelentkezéssel (17. rész)

Az Angular jegyzetsorozat 17. részének backendje. A 16. rész `tarsasjatek-api` projektjére épül: a végpontok ugyanazok, de a módosításhoz már bejelentkezés kell (Sanctum token), a törléshez admin szerep. Az Angular oldal a `tarsasjatek-minta-19` projektben van.

Laravel 13 · Sanctum · SQLite

## Ki mit csinálhat?

| Végpont | Vendég | Bejelentkezett | Admin |
|---|---|---|---|
| `GET /api/games`, `GET /api/games/{id}` | igen | igen | igen |
| `POST /api/games`, `PUT`/`PATCH /api/games/{id}` | 401 | igen | igen |
| `DELETE /api/games/{id}` | 401 | 403 | igen |
| `POST /api/logout`, `GET /api/user` | 401 | igen | igen |

## Bejelentkezés

`POST /api/login` `{ "email": "…", "password": "…" }` → `{ "user": { …, "isAdmin": false }, "token": "1|…" }`.
A további kérésekben a token az `Authorization: Bearer 1|…` fejlécbe kerül. Rossz adatoknál 401.

Felhasználók (jelszó: `password`): `admin@example.com` (admin), `test@example.com`.

## Ami a 16. részhez képest új

| Fájl | Mit csinál? |
|---|---|
| `app/Http/Controllers/AuthController.php` | login, logout, user |
| `app/Http/Requests/LoginRequest.php` | a bejelentkezés validálása |
| `app/Http/Resources/UserResource.php` | a felhasználó adatai, jelszó nélkül |
| `app/Policies/GamePolicy.php` | a törlés csak adminnak |
| `database/migrations/…_add_is_admin_to_users_table.php` | admin szerep |
| `database/seeders/UserSeeder.php` | a két próbafelhasználó |
| `routes/api.php` | a `auth:sanctum` csoport |
| `bootstrap/app.php` | 401 és 403 JSON-ként |

## Indítás

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
php artisan serve           # http://localhost:8000
```

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.

## Kipróbálás

`api.http` – a végpontok a VS Code REST Client bővítményhez. Előbb a két bejelentkezést kell elküldeni.
