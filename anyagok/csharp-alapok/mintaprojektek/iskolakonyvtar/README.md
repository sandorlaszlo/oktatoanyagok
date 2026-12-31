# Iskolai könyvtár – C# alapok mintaprojekt

A „C# alapok” sorozat 18. részének (Több osztály együtt) teljes, futtatható példája: könyvek kölcsönzése, visszavétele és listázása műfaj szerint.

## Indítás

Az `IskolaKonyvtar/IskolaKonyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Mufaj.cs` | enum a lehetséges műfajokkal |
| `Olvaso.cs`, `Konyv.cs` | az elemek; a `Konyv.Kolcsonzo` null, ha a könyv bent van |
| `Konyvtar.cs` | kezelőosztály: listák, keresés, legfeljebb két könyv olvasónként |
| `Program.cs` | menü, bekérés, kiírás, hibakezelés |
