# Jegyzetfüzet API – alap (1–6. rész)

A „Laravel REST API” elméleti sorozat 1–6. részének példaprojektje. Bejelentkezés még nincs benne: az a 7. résztől jön, a jogosultság és tesztek projektben.

| Rész | Téma | Főbb fájlok |
|---|---|---|
| 1. | Adatbázis | migrációk, `Category`, `Note`, `Tag` (N:M a `note_tag` táblán át), factory-k, seederek |
| 2. | Végpontok és Resource | `routes/api.php`, `CategoryController`, `NoteController`, `*Resource`, JSON-hibák a `bootstrap/app.php`-ban |
| 3. | Validálás | `Store…Request`, `Update…Request` (tömb, `distinct`, saját üzenetek) |
| 4. | Szűrés, rendezés, lapozás | `IndexNoteRequest`, `NoteController::index` |
| 5. | Query Builder és Eloquent | `NoteQueryBuilderController` (ugyanaz a lista Query Builderrel), `StatsController` (count, avg, groupBy, having) |
| 6. | Üzleti logika | `max_notes` limit, `ensureCategoryHasRoom`, `DB::transaction`, `POST notes/move`, 409 a nem üres kategória törlésekor |

A 6. rész mozis és parkolós példái (increment/decrement, díjszámítás) csak a jegyzetben szerepelnek.

## Indítás

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
php artisan serve
```

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.

A végpontok kipróbálása: `api.http` (VS Code REST Client). Automatikus tesztek a 8. résztől vannak.
