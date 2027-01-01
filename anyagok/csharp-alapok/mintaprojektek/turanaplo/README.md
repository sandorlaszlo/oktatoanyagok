# Túranapló – C# alapok mintaprojekt

A „C# alapok” sorozat 19. részének (Szövegfájlok) teljes, futtatható példája: induláskor betölti a túrákat a `turak.csv` fájlból, kilépéskor visszaírja őket.

## Indítás

A `Turanaplo/Turanaplo.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
A `turak.csv` fordításkor a `bin\Debug\net10.0` mappába másolódik (*Copy if newer*), a program ott olvassa és írja. Egy sora szándékosan hibás.
A tizedesvessző miatt magyar területi beállítású Windowsra készült.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Tura.cs` | egy túra, `Sorbol` és `Sorba`: átalakítás szövegből és szöveggé |
| `Naplo.cs` | kezelőosztály: betöltés, mentés, összesítés |
| `Program.cs` | menü, bekérés, hibakezelés |
