# Jegyzetfüzet API – jogosultság és tesztek (7–8. rész)

A „Laravel REST API” elméleti sorozat 7–8. részének példaprojektje. Az 1–6. rész alap projektjére épül: minden ottani végpont megmaradt, de mostantól a jegyzeteknek gazdájuk van, és a projektben automatikus tesztek is vannak.

| Rész | Téma | Főbb fájlok |
|---|---|---|
| 7. | Bejelentkezés és jogosultság | `AuthController`, `LoginRequest`, `RegisterRequest`, `UserResource`, `NotePolicy`, `CategoryPolicy`, az `is_admin` és a `user_id` migrációja, 401/403 a `bootstrap/app.php`-ban |
| 8. | Automatikus tesztek | `tests/Feature` (Pest és PHPUnit formában is), `tests/Unit/ReadingTime…`, `app/Support/ReadingTime.php` |

## Ki mit csinálhat?

| Végpont | Vendég | Bejelentkezett | Admin |
|---|---|---|---|
| `GET categories`, `GET categories/{id}`, `GET tags` | igen | igen | igen (a kategória jegyzeteivel) |
| `POST/PATCH/DELETE categories` | 401 | 403 | igen |
| `notes`, `notes/move`, `notes-qb`, `categories/{id}/notes` | 401 | csak a saját jegyzetei | mind |
| `POST tags` | 401 | igen | igen |
| `GET stats` | 401 | 403 | igen |

A kategóriák a `CategoryPolicy`-n, a jegyzetek a `NotePolicy`-n át dőlnek el, a statisztika egy `Gate::define('view-stats', …)` szabállyal (`AppServiceProvider`).

## Indítás

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
php artisan serve
```

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.
Felhasználók (jelszó: `password`): `admin@example.com` (admin), `test@example.com`.

## Kipróbálás és tesztek

- `api.http` – a végpontok (VS Code REST Client). Előbb a két bejelentkezést kell elküldeni.
- `php artisan test` – az összes teszt.

A 8. rész ugyanazokat a teszteket kétféleképpen mutatja be, ezért mindkét forma megvan:

| Pest | PHPUnit |
|---|---|
| `tests/Feature/NoteTest.php`, `NoteBeforeEachTest.php` | `tests/Feature/NotePhpUnitTest.php` |
| `tests/Feature/CategoryTest.php` | `tests/Feature/CategoryPhpUnitTest.php` |
| `tests/Unit/ReadingTimeTest.php` | `tests/Unit/ReadingTimePhpUnitTest.php` |

A `tests/Feature/BusinessRulesTest.php` az 1–6. rész szabályait (címkék, kategórialimit, áthelyezés, 409, statisztika) ellenőrzi bejelentkezett felhasználóval.
