# Könyvtár – EF Core Code First és migrációk mintaprojekt

A „C# és MySQL: Entity Framework Core haladó” jegyzet teljes, futtatható példája. Az adatbázis (`konyvtar_ef`) a C#-modellből készül, migrációkkal; a könyvek ISBN-mezőt is kapnak egy második migrációval. A régi `konyvtar` adatbázist nem érinti.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban, majd futtatás (F5).
   SQL-importra nincs szükség: a program induláskor `Database.Migrate()`-tel létrehozza a `konyvtar_ef` adatbázist, és lefuttatja a migrációkat (kezdő adatokkal együtt).

Ha nem helyi XAMPP-ot használunk, a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

> Minden EF Core csomag 9.0.x legyen (Pomelo 9.0.0 mellett)! A NuGet-kezelőben ne frissítsük őket 10-esre.

## Migrációk parancssorból

```
dotnet tool install --global dotnet-ef --version 9.0.23

dotnet ef migrations list           # a migrációk és állapotuk
dotnet ef database update           # az adatbázis a legfrissebb migrációig
dotnet ef database update Kezdeti   # visszaállítás az első migrációra (az Isbn oszlop törlődik)
dotnet ef migrations script         # a migrációk SQL-szkriptként
```

A parancsokat a `Konyvtar` mappában (a `.csproj` mellett) kell kiadni, futó XAMPP MySQL mellett.

## Mit mutat be?

| Funkció | Hol van? | Jegyzet fejezet |
|---|---|---|
| SQL naplózása az Output ablakba (`LogTo`) | `KonyvtarContext.OnConfiguring` | 2. |
| Lekérdezés követés nélkül (`AsNoTracking`) | `Konyv.Betoltes()`, `Kereses()`, `EgyKonyv()` | 3. |
| Módosítás csak a változott oszlopokra (`Find` + `SetValues`) | `Konyv.Modositas()` | 4. |
| `ExecuteDelete`, `ExecuteUpdate` | `Konyv.Torles()`, `Visszahozas()` | 5. |
| Explicit tranzakció feltételes `ExecuteUpdate`-tel | `Konyv.Kolcsonzes()` | 6. |
| Code First modell: hosszak, pontosság, egyedi index, CHECK, `Restrict`, magyar összevetés, `HasData` | `KonyvtarContext.OnModelCreating` | 8., 9. |
| Migrációk: `Kezdeti`, `IsbnHozzaadasa` | `Migrations` mappa | 10., 11. |
| Migrációk futtatása induláskor (`Database.Migrate()`) | `MainWindow.Window_Loaded` | 10. |

## Mi változott az EF Core alapok mintaprojekthez képest?

- `Konyvtar.csproj`: új csomag, a **Microsoft.EntityFrameworkCore.Design 9.0.23** (a migrációkhoz).
- `Adatbazis.cs`: új adatbázis, `konyvtar_ef`.
- `KonyvtarContext.cs`: a teljes modell Fluent API-val, kezdő adatok, naplózás.
- `Konyv.cs`: új `Isbn` tulajdonság; a 4. rész adatelérési mintái.
- `Migrations` mappa: a két migráció és a modell-snapshot (az EF Core generálta).
- `KonyvWindow.xaml(.cs)`: ISBN-mező; `MainWindow.xaml`: ISBN-oszlop; `MainWindow.xaml.cs`: `Database.Migrate()` induláskor.

## Fájlok

- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring
- `Konyvtar/KonyvtarContext.cs` – a DbContext és a modell beállításai
- `Konyvtar/Konyv.cs`, `Konyvtar/Mufaj.cs` – entitások és adatelérés
- `Konyvtar/Migrations/` – migrációk
- `Konyvtar/MainWindow.xaml(.cs)`, `Konyvtar/KonyvWindow.xaml(.cs)` – felület
