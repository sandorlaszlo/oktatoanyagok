# Ötletláda – Inertia és Vue

A „Laravel fullstack” sorozat 11–18. részének mintaprojektje. Ugyanaz az Ötletláda, mint a Blade-változat, de az oldalai Vue-komponensek, és újratöltés nélkül váltanak.

| Rész | Téma | Főbb fájlok |
|---|---|---|
| 11. | Inertia bekötése | `resources/views/app.blade.php`, `resources/js/app.js`, `HandleInertiaRequests`, `IdeaResource`, `pages/ideas/Index`, `pages/ideas/Show` |
| 12. | Elrendezés, közös adatok, jogosultság | `layouts/AppLayout`, `components/NavLink`, `FlashMessage`, `HandleInertiaRequests::share()` |
| 13. | Űrlapok | `components/IdeaForm`, `CommentForm`, `DeleteButton`, `pages/auth/`, `pages/ErrorPage`, `AppServiceProvider` |
| 14. | Szűrés, lapozás, részleges újratöltés | `pages/ideas/Index`, `components/FilterBar`, `PageLinks`, `IdeaController@index` |
| 15. | Azonnali felület | `resources/js/voting.js`, `components/VoteButton`, `pages/Board` |
| 16. | Tesztelés | `tests/Feature/`, `tests/js/`, `vitest.config.js` |
| 17. | API az alkalmazás mellett | `routes/api.php`, `Api/IdeaController`, `app/Actions/`, `components/SimilarIdeas` |
| 18. | Kezdőcsomag, SSR, élesítés | `vite.config.js`, `package.json`, `.env.example` |

A `pages`, `layouts` és `components` mappa a `resources/js` alatt van. A projekt a 18. rész végi állapotot tartalmazza.

## Indítás

PHP 8.4 és Node.js 22 (legalább 22.12) vagy újabb kell hozzá.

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

## Belépés

| E-mail | Jelszó | Szerep |
|---|---|---|
| `admin@example.com` | `password` | admin: látja a táblát, állapotot állít, bármit töröl |
| `anna@example.com` | `password` | felhasználó |
| `bence@example.com` | `password` | felhasználó |

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.

## Tesztek

```bash
php artisan test    # a szerver: oldalak, propok, jogosultság, API
npm test            # a Vue-komponensek
```

## Szerveroldali megjelenítés (18. rész)

Alapból ki van kapcsolva. Bekapcsolás: a `.env` fájlban `INERTIA_SSR_ENABLED=true`, majd `npm run build`, és a szerver mellett fusson a `php artisan inertia:start-ssr`.
