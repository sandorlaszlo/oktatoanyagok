# Vue-alapok – Ötletláda a böngészőben

A „Laravel fullstack” sorozat 8–10. részének mintaprojektje. Laravel nélkül fut: az ötletek egy JSON-fájlból jönnek (public/ideas.json).

| Rész | Téma | Fájlok |
|---|---|---|
| 8. | Az első Vue-komponens | `src/part8/IdeaPanel.vue` |
| 9. | Listák, feltételek, v-model | `src/part9/IdeaList.vue` |
| 10. | Komponensek egymás között | `src/part10/`: `IdeaBoard`, `FilterBar`, `BasePanel`, `IdeaForm`, `IdeaCard`, `BaseCard`, `VoteButton`, `StatusBadge`, `useIdeas.js` |

A menüt és a részek közötti váltást az `src/App.vue` adja.

## Indítás

Node.js 22 (legalább 22.12) vagy újabb kell hozzá.

```bash
npm install
npm run dev
```

Megnyitás: a terminálban kiírt cím, általában http://localhost:5173. Egy rész a címből is megnyitható: `/#9`.

Az új ötletek és a szavazatok csak a böngésző memóriájában élnek, újratöltéskor elvesznek. Mentésük a 11. résztől, Laravellel és Inertiával következik.
