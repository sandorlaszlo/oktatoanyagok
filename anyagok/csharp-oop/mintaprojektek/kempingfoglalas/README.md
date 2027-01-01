# Kemping – C# OOP mintaprojekt

A „C# OOP” sorozat 2. részének (Osztálydiagram és kapcsolatok) teljes, futtatható példája: parcellák foglalása, érkezés és távozás. A diagramja a jegyzet 6. szakaszában van.

## Indítás

A `KempingFoglalas/KempingFoglalas.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Tipus.cs` | enum: sátor, lakókocsi, faház |
| `Vendeg.cs` | név és telefonszám |
| `Foglalas.cs` | egy vendég és az éjszakák száma: `→ 1 Vendeg` |
| `Parcella.cs` | `→ 0..1 Foglalas`, null, ha szabad |
| `Kemping.cs` | `→ * Parcella`, kompozíció: a parcellákat ő hozza létre |
| `Program.cs` | menü, bekérés, hibakezelés |
