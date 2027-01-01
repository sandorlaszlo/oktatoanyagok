# Pénztárgép – C# OOP mintaprojekt

A „C# OOP” sorozat 6. részének (Interfész) teljes, futtatható példája: készpénz, bankkártya és ajándékkártya ugyanannál a pénztárnál, részfizetéssel.

## Indítás

A `PenztarGep/PenztarGep.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `IFizetoeszkoz.cs` | az interfész: `Nev` és `Levon(int osszeg)` |
| `Keszpenz.cs`, `Bankkartya.cs`, `Ajandekkartya.cs` | három, egymástól független megvalósítás |
| `Penztar.cs` | csak az interfészt ismeri |
| `Program.cs` | vásárlás és fizetés |

Az `Ajandekkartya` az 1. rész Kártyaboltjából tér vissza. Ha minden fizetőeszköz kifogy, a program tovább kérdez: ennek kezelése a jegyzet egyik továbbfejlesztési feladata.
