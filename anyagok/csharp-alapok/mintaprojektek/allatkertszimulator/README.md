# Állatkert-szimulátor – C# alapok mintaprojekt

A „C# alapok” sorozat 23. részének (Záró projekt) teljes programja: húsz nap, ötszáz tallér, és a cél háromezer. A játékszabályok a jegyzet 1. szakaszában olvashatók.

## Indítás

Az `AllatkertSzimulator/AllatkertSzimulator.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
A `mentes.txt` kilépéskor a `bin\Debug\net10.0` mappában jön létre, a játék végén törlődik.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `fajok.csv` | az állatfajok adatai: táplálék, napi adag, ár, vonzerő |
| `Felsorolasok.cs` | `Taplalek` és `Idojaras` enum |
| `Faj.cs`, `Allat.cs` | egy faj (a fájl egy sora), és egy állat a szabályaival |
| `Raktar.cs` | takarmánykészlet szótárban |
| `NapiJelentes.cs` | egy nap eredménye |
| `Allatkert.cs` | a játék motorja: vásárlás, etetés, egy nap lejátszása, mentés és betöltés |
| `Program.cs` | menü, bekérés, kiírás |

Az `Allatkert` osztály nem ír a képernyőre, ezért próbaprogrammal vagy robotjátékossal is használható (23.8 gyakorlat).
