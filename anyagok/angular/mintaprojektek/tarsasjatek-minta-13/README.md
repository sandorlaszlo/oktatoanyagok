# Társasjáték-gyűjtemény (Angular mintaprojekt, 13. rész)

Az Angular jegyzetsorozat példaalkalmazása a 13. rész végi állapotban:
pipe-ok, tartalomvetítés, életciklus, saját direktívák, routing (több oldal),
REST API json-serverrel (HttpClient), signalos service-ek és reaktív űrlap
szinkron és aszinkron validátorokkal.

Angular 22 · Tailwind CSS 4 · zoneless · json-server 0.17.4

## Indítás (két terminál)

```bash
npm install

npm run api      # 1. terminál: REST API a http://localhost:3000 címen (db.json)
npm start        # 2. terminál: az alkalmazás a http://localhost:4200 címen
```

A db.json-ba íródnak a módosítások. Az eredeti adatokhoz a fájlt kell visszaállítani.

## Oldalak

- `/games` – lista szűrővel
- `/games/new` – új játék (reaktív űrlap)
- `/games/:id` – adatlap
- `/games/:id/edit` – szerkesztés
- `/evening` – játékest stopperrel
