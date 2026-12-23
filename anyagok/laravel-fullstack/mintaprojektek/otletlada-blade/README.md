# Ötletláda – Blade

A „Laravel fullstack” sorozat közös példája: ötleteket lehet beküldeni, szavazni rájuk és hozzászólni. Ez a projekt a 2–3. rész állapotát tartalmazza.

| Rész | Téma | Főbb fájlok |
|---|---|---|
| 2. | JSON helyett HTML | `routes/web.php`, `IdeaController`, `IdeaStatus` enum, migrációk és seederek, `vite.config.js`, `errors/404.blade.php` |
| 3. | Blade-sablonok és komponensek | `components/layout`, `nav-link`, `card`, `idea-card`, `status-badge`, `ideas/index`, `ideas/show` |

Űrlapok, keresés és belépés nincs benne: a 4–7. rész az [otletlada-teljes](../otletlada-teljes/) projektben folytatódik.

## Indítás

PHP 8.4 és Node.js 22 (vagy újabb) kell hozzá.

```bash
composer install
copy .env.example .env      # Linux/macOS: cp .env.example .env
php artisan key:generate
npm install
npm run build
php artisan serve
```

Megnyitás: http://localhost:8000

Fejlesztés közben az `npm run build` helyett egy második terminálban fusson az `npm run dev`: így a módosítás azonnal látszik.

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.

Tesztek: `php artisan test`
