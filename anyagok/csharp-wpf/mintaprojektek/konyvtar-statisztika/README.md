# Könyvtár-statisztikák – C# WPF mintaprojekt

A „C# WPF” sorozat 14. részének (LINQ haladóknak I.) futtatható példája: a könyvtár adataiból statisztikák egy öt fülből álló ablakban.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Az adatfájl (`konyvtar.json`) ugyanaz, mint a 10–13. részben; ez a program csak olvassa.

## Mit mutat be?

| Fül | LINQ | Hol van? |
|---|---|---|
| fejléc | `Select(…).Distinct().Count()` – szerzők és műfajok száma | `Window_Loaded` |
| Műfajok | `GroupBy` + `Select(g => new { … })` névtelen típus a DataGridben; a csoportok bejárása (`Key`, elemek) | `MufajStatisztika()` |
| Évtizedek | `GroupBy(k => k.KiadasEve / 10 * 10)` – számolt kulcs | `Evtizedek()` |
| Toplista | `OrderByDescending(…).Take(n)` | `Toplista()` |
| Lapozás | `OrderBy(…).Skip((oldal - 1) * meret).Take(meret)` | `Lapozas()` |
| Azonosító | `ToDictionary(k => k.Id)`, `TryGetValue`; olvasók szótárban | `btnKeres_Click` |

## Fájlok

- `Konyvtar/konyvtar.json`, `Konyvtar/Modell.cs` – változatlanul a 10. részből
- `Konyvtar/MainWindow.xaml(.cs)` – a felület és a lekérdezések
