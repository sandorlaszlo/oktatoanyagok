# Csomagautomata – C# alapok mintaprojekt

A „C# alapok” sorozat 16. részének (Kivételkezelés) teljes, futtatható példája: háromrekeszes csomagautomata, amely kivétellel jelzi, ha valami nem lehetséges.

## Indítás

A `Csomagautomata/Csomagautomata.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Automata.cs` | a rekeszek és a szabályok: `Betesz`, `Kivesz`, `throw` |
| `Program.cs` | menü, egyetlen közös `try`–`catch` |

Rossz adatnál `ArgumentException`, lehetetlen állapotnál `InvalidOperationException` keletkezik.
