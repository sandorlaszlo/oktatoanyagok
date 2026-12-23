# Ötletláda – teljes Blade-változat

A „Laravel fullstack” sorozat 4–7. részének mintaprojektje. Az [otletlada-blade](../otletlada-blade/) folytatása: be lehet lépni, ötletet beküldeni, módosítani, szavazni, hozzászólni, és van élő kereső.

| Rész | Téma | Főbb fájlok |
|---|---|---|
| 4. | Űrlapok | `IdeaController`, `IdeaRequest`, `lang/hu/validation.php`, `ideas/form`, `ideas/create`, `ideas/edit`, `components/field`, `button`, `flash` |
| 5. | Lista: szűrés és lapozás | `IdeaController@index`, `Idea::filter`, `ideas/index`, `ideas/filters`, `pagination/links` |
| 6. | Belépés, szavazás, jogosultság | `AuthController`, `VoteController`, `CommentController`, `IdeaStatusController`, `IdeaPolicy`, `auth/login`, `auth/register`, `errors/403`, `errors/419` |
| 7. | Alpine.js és Livewire | `ideas/form` (számláló), `ideas/show` (törlés megerősítése), `livewire/idea-list`, `pagination/live`, `ideas/live` |

A projekt a 7. rész végi állapotot tartalmazza.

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

Megnyitás: http://localhost:8000, az élő lista a `/live` címen.

Fejlesztés közben az `npm run build` helyett egy második terminálban fusson az `npm run dev`: így a módosítás azonnal látszik.

## Belépés

| E-mail | Jelszó | Szerep |
|---|---|---|
| `admin@example.com` | `password` | admin: állapotot állít, bármit töröl |
| `anna@example.com` | `password` | felhasználó |
| `bence@example.com` | `password` | felhasználó |

Az adatbázis (`database/database.sqlite`) feltöltve érkezik. Újratöltés: `php artisan migrate:fresh --seed`.

Tesztek: `php artisan test`
