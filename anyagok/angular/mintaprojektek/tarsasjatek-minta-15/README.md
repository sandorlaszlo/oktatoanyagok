# Társasjáték-gyűjtemény (Angular mintaprojekt, 15. rész)

Az Angular jegyzetsorozat példaalkalmazása a 15. rész végi állapotban, még json-serverrel:
signalos adatlekérés (`httpResource`, `rxResource`, `toSignal`, láncolt resource) és
Signal Forms űrlap (séma, `validateHttp`, `submission`, `linkedSignal`).

Angular 22 · Tailwind CSS 4 · zoneless · json-server 0.17.4

## Indítás (két terminál)

```bash
npm install

npm run api      # 1. terminál: REST API a http://localhost:3000 címen (db.json)
npm start        # 2. terminál: az alkalmazás a http://localhost:4200 címen
```

A db.json-ba íródnak a módosítások. Az eredeti adatokhoz a fájlt kell visszaállítani.

## Ami a 13. részhez képest változott

| Rész | Fájlok |
|---|---|
| 14. Signalos adatlekérés | `services/game.service.ts` (httpResource), `pages/game-details-page` (httpResource, láncolt resource), `pages/game-form-page` (rxResource) |
| 15. Signal Forms | `forms/game-form.model.ts`, `forms/game-form.schema.ts`, `pages/game-form-page` (a `validators` mappa megszűnt) |

## Oldalak

- `/games` – lista szűrővel
- `/games/new` – új játék (Signal Forms)
- `/games/:id` – adatlap a hasonló játékokkal
- `/games/:id/edit` – szerkesztés
- `/evening` – játékest stopperrel
