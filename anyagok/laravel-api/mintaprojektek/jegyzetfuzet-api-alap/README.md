# Jegyzetfüzet API – alap (1–5. rész)

A „Laravel REST API” elméleti sorozat 1–5. részének példaprojektje: kategóriák, jegyzetek, címkék (N:M), kategórialimit, szűrés, lapozás, tranzakció. Bejelentkezés még nincs benne (az a 6. rész).

## Indítás

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
php artisan serve
```

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.

A végpontok kipróbálása: `api.http` (VS Code REST Client). Tesztek: `php artisan test`.
