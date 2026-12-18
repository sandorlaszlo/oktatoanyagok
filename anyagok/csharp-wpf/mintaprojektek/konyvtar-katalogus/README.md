# Könyvtár-katalógus – C# WPF mintaprojekt

A „C# WPF” sorozat 16. részének (Lekérdezések a felületen) futtatható példája: élő szűrés, kártyák az adatokból, kijelölés és visszakeresés.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Az adatfájl (`konyvtar.json`) ugyanaz, mint a 10–15. részben; ez a program csak olvassa.

## Mit mutat be?

| Rész | Megoldás | Hol van? |
|---|---|---|
| szűrősáv | keresés (címben és szerzőben, kis-/nagybetű nélkül), műfaj „(mind)”-del, csak a polcon lévők, rendezés; egy közös `Szuro_Valtozott` kezelő négy eseményre, `IsLoaded`-őr | `Szuro_Valtozott`, `Szures()` |
| lánc | `IEnumerable<Konyv>` változó, feltételenként egy `Where`, `switch` a rendezésre, egyetlen `ToList()` | `Szures()` |
| Lista fül | DataGrid `KonyvSor` sorosztállyal; kijelöléskor a könyv a szótárból (`konyvSzerint[sor.Id]`) | `KonyvSor.cs`, `dgrKonyvek_SelectionChanged` |
| Kártyák fül | `KartyaKeszites(Konyv k)`, `WrapPanel.Children.Clear()` és `Add`, a gomb `Tag`-jében a könyv | `Kartyak()`, `Reszletek_Click` |
| részletek | a könyv adatai és kölcsönzései az olvasó nevével | `Reszletek()` |
| összesítő sor | `Count`, `Sum`, `Average` a szűrt listára; üres eredmény kezelése | `Szures()` |

## Fájlok

- `Konyvtar/konyvtar.json`, `Konyvtar/Modell.cs` – változatlanul a 10. részből
- `Konyvtar/KonyvSor.cs` – a DataGrid sorosztálya
- `Konyvtar/MainWindow.xaml(.cs)` – a felület és a lekérdezések
