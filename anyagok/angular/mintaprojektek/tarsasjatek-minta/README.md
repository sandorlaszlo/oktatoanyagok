# Társasjáték-gyűjtemény (Angular mintaprojekt)

Az Angular jegyzetsorozat (1–8. rész) példaalkalmazása, a 8. rész végi állapotban:
komponensek, @Input/@Output, signalok, szűrés ngModel-lel, validált űrlap,
service-ek és teljes CRUD (felvétel, szerkesztés, törlés), játékest-lista.

Angular 22 · Tailwind CSS 4 · zoneless

## Indítás

```bash
npm install
ng serve -o
```

Az alkalmazás a http://localhost:4200 címen indul.

## Szerkezet

- `src/app/models` – a modellek (BoardGame, GameFilterModel, GameFormModel)
- `src/app/data` – a mintaadatok
- `src/app/services` – GameService, EveningService, GameFormService
- `src/app/components` – game-list, game-card, game-filter, game-form, evening-panel
