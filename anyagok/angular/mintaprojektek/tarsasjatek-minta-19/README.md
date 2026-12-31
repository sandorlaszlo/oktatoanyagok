# Társasjáték-gyűjtemény (Angular mintaprojekt, 16–19. rész)

Az Angular jegyzetsorozat példaalkalmazása a sorozat végén: Laravel backend,
bejelentkezés tokennel, automatikus tesztek és éles build.

Angular 22 · Tailwind CSS 4 · zoneless · Signal Forms · Vitest

## Indítás

A backend a `tarsasjatek-api-auth` Laravel projekt (ugyanebben a mappában). Előbb azt kell elindítani:

```bash
# 1. terminál: tarsasjatek-api-auth
php artisan serve           # http://localhost:8000

# 2. terminál: ez a projekt
npm install
npm start                   # http://localhost:4200
```

Felhasználók (jelszó: `password`): `admin@example.com` (admin, törölhet is), `test@example.com`.

A 16. rész állapotához (bejelentkezés nélkül) a `tarsasjatek-api` backend tartozik. Ezzel a projekttel együtt a módosításokra 401-et ad, mert ez a változat már bejelentkezést vár.

## Parancsok

| Parancs | Mit csinál? |
|---|---|
| `npm start` | fejlesztői szerver (`environment.development.ts`: http://localhost:8000/api) |
| `npm test` | a Vitest tesztek, figyelő módban; egyszer: `npm test -- --watch=false` |
| `npm run build` | éles build a `dist/board-games/browser` mappába (`environment.ts`) |
| `ng build --base-href /tarsasjatek/` | éles build egy mappába telepítéshez |

## Ami a 15. részhez képest változott

| Rész | Fájlok |
|---|---|
| 16. Laravel backend | `api.config.ts`, `models/api-response.model.ts`, `services/game-api.service.ts`, `forms/server-errors.ts`, a `parse` a resource-okban |
| 17. Bejelentkezés | `services/auth.service.ts`, `interceptors/auth.interceptor.ts`, `guards/auth.guard.ts`, `pages/login-page`, `app.config.ts`, `app.routes.ts` |
| 18. Tesztelés | a `*.spec.ts` fájlok, `testing/test-data.ts`, `angular.json` (`test`), `vitest` és `jsdom` |
| 19. Élesítés | `src/environments`, `public/.htaccess`, `angular.json` (`fileReplacements`) |

## Oldalak

- `/games` – lista szűrővel
- `/games/:id` – adatlap
- `/games/new`, `/games/:id/edit` – csak bejelentkezve (guard)
- `/evening` – játékest
- `/login` – bejelentkezés
