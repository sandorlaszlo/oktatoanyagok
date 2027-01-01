# Vetélkedő – C# OOP mintaprojekt

A „C# OOP” sorozat 5. részének (Absztrakt osztály) teljes, futtatható példája: feleletválasztós, igaz-hamis és becslős kérdések egyetlen játékban.

## Indítás

A `Vetelkedo/Vetelkedo.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Kerdes.cs` | `abstract` ősosztály: `Helyes` és `Megoldas` kötelező, `Segitseg` választható, a `Kiir` sablonmetódus |
| `ValasztosKerdes.cs`, `IgazHamisKerdes.cs`, `BecslosKerdes.cs` | leszármazottak, mindegyik a saját ellenőrzésével |
| `Jatek.cs` | a játék menete: csak a `Kerdes` osztályt ismeri |
| `Program.cs` | a kérdések felvétele és az eredmény |
