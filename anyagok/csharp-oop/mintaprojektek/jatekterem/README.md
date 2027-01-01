# Játékterem – C# OOP mintaprojekt

A „C# OOP” sorozat 7. részének (Generikus osztály és IComparable) teljes, futtatható példája: flipper- és ügyességipálya-eredmények ugyanazzal a generikus ranglistával.

## Indítás

A `JatekTerem/JatekTerem.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Ranglista.cs` | `Ranglista<T>`, `where T : IComparable<T>`: beszúrás a helyére, a legjobb három marad |
| `FlipperEredmeny.cs` | `IComparable`, a több pont a jobb |
| `PalyaEredmeny.cs` | `IComparable`, a kevesebb idő a jobb |
| `Program.cs` | menü, bekérés, generikus `Kiir<T>` metódus |

Tört számot magyar Windowson vesszővel kell beírni (pl. `48,3`).
