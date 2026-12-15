# Jegyzetfüzet API – éles üzem (9–14. rész)

A „Laravel REST API” elméleti sorozat 9–14. részének példaprojektje. A 7–8. rész jogosultság és tesztek projektjére épül: minden ottani végpont és teszt megmaradt (kategóriák, jegyzetek, címkék, szűrés, kategórialimit, áthelyezés, bejelentkezés, jogosultság), és ezeket teszi hozzá:

| Rész | Téma | Főbb fájlok |
|---|---|---|
| 9. | Fájlfeltöltés | `AttachmentController`, `AvatarController`, `StoreAttachmentRequest` |
| 10. | Háttérfeladatok, e-mail, ütemezés | `ExportNotesJob`, `NoteShared` + `SendNoteSharedMail`, `ExportReady`, `PruneExports`, `routes/console.php` |
| 11. | Biztonság élesben | `AppServiceProvider` (korlátok), `TokenController`, `PasswordResetController`, `SecurityHeaders`, `config/cors.php` |
| 12. | Dokumentáció és verziózás | `docs/openapi.yaml`, `docs/versioning-example/` |
| 13. | Adatbázis élesben | soft delete + `TrashController`, index-migráció, `Model::shouldBeStrict`, gyorsítótár a `CategoryController`-ben |
| 14. | Telepítés és üzemeltetés | `HealthController`, `AssignRequestId`, `docs/github-actions/tests.yml` |

## Amit a 9–14. rész a korábbi kódon megváltoztatott

- **Soft delete (13.):** a `DELETE /api/notes/{id}` a kukába tesz. A kukás jegyzet nem foglal helyet a kategóriában, ezért visszaállításkor (`TrashController::restore`) újra ellenőrizni kell a kategórialimitet. A nem üres kategória törlésénél a kukás jegyzetek is számítanak (409).
- **Query Builder és soft delete (13.):** a `DB::table('notes')` nem tud a kukáról, ezért a `StatsController` és a `NoteQueryBuilderController` kézzel zárja ki (`whereNull('deleted_at')`).
- **Szigorú mód (13.):** a nem fillable `tags` mezőt a `NoteController` kiveszi, mielőtt a `create()`/`update()` megkapja (`Arr::except`).
- **Token-jogosultságok (11.):** minden módosító végpont (`notes`, `notes/move`, `tags`, csatolmányok, kuka…) `notes:write` jogosultságú tokent kér. A tesztekben a `tests/TestCase.php` `actingAs()` metódusa ad teljes jogú tokent.

## Indítás

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
php artisan storage:link    # a profilképekhez (9. rész)
php artisan serve
```

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.
Felhasználók (jelszó: `password`): `admin@example.com` (admin), `test@example.com`.

A háttérfeladatokhoz (10. rész) egy második terminálban: `php artisan queue:work`, az ütemezőhöz: `php artisan schedule:work`.
A levelek a `storage/logs/laravel.log` fájlba kerülnek (`MAIL_MAILER=log`).

## Kipróbálás és tesztek

- `api.http` – az 1–14. rész végpontjai (VS Code REST Client). Előbb a két bejelentkezést kell elküldeni.
- `php artisan test` – 77 teszt.
- `vendor/bin/pint --test` – kódstílus.

## A verziózás mintája (12. rész)

A `/api/v1` és `/api/v2` útvonalakat egy külön másolaton próbáltuk ki, hogy a többi rész útvonalai (`/api/...`) ne változzanak. Az ehhez szükséges fájlok a `docs/versioning-example/` mappában vannak, a projektbeli helyükkel azonos szerkezetben.

## GitHub Actions (14. rész)

A `docs/github-actions/tests.yml` fájlt GitHubra feltöltés előtt a `.github/workflows/` mappába kell másolni: a GitHub csak onnan futtatja.
