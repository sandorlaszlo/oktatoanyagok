# Edzésnapló – C# OOP mintaprojekt

A „C# OOP” sorozat 4. részének (Polimorfizmus) teljes, futtatható példája: futás, úszás és erősítés egy közös naplóban, mindegyik a saját kalóriaszámításával.

## Indítás

A `EdzesNaplo/EdzesNaplo.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Edzes.cs` | ősosztály: `virtual` `Kaloria()` és `Reszletek()`, közös `ToString` |
| `Futas.cs`, `Uszas.cs`, `Erosites.cs` | leszármazottak: `override`, `base.Kaloria()` |
| `HegyiFutas.cs` | a `Futas` leszármazottja, az ős eredményét egészíti ki |
| `Naplo.cs` | kezelőosztály: összesítés egyetlen ciklussal, `is Futas` csak a kilométerekhez |
| `Program.cs` | menü, bekérés, hibakezelés |

Tört számot magyar Windowson vesszővel kell beírni (pl. `6,2`). A kalóriaszámítás egyszerűsített, csak a példához készült.
