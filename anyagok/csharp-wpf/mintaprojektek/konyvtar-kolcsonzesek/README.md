# Kölcsönzési napló – C# WPF mintaprojekt

A „C# WPF” sorozat 15. részének (LINQ haladóknak II.) futtatható példája: a könyvtár kölcsönzései olvasókkal összekapcsolva, egy négy fülből álló ablakban.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Az adatfájl (`konyvtar.json`) ugyanaz, mint a 10–14. részben; ez a program csak olvassa.

## Mit mutat be?

| Fül | LINQ | Hol van? |
|---|---|---|
| fejléc | `SelectMany(k => k.Kolcsonzesek)` – az összes kölcsönzés egy listában | `Window_Loaded` |
| Nyitott kölcsönzések | lekérdező forma: két `from` (SelectMany), `where`, `join … on … equals`, `orderby`, `select new { … }` | `NyitottKolcsonzesek()` |
| Olvasók | `SelectMany` eredményválasztóval (könyv + kölcsönzés), szűrés a kijelölt olvasóra | `lbxOlvasok_SelectionChanged` |
| Rangsor | olvasónként `Select` + `Count` (a kölcsönzés nélküli olvasó is benne van); osztályonként `Join` + `GroupBy` | `Rangsor()` |
| Műfajok és olvasók | `Intersect`, `Union`, `Except` két műfaj olvasóin; `Except` a még nem kölcsönzött olvasókra | `Mufaj_Valtozott`, `Kimaradtak()` |

## Fájlok

- `Konyvtar/konyvtar.json`, `Konyvtar/Modell.cs` – változatlanul a 10. részből
- `Konyvtar/MainWindow.xaml(.cs)` – a felület és a lekérdezések
