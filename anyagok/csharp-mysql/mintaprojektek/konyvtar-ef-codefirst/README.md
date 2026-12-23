# Könyvtár (EF Core Code First) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 10. részének (Entity Framework Core haladó) teljes, futtatható példája. Az adatbázis (`konyvtar_ef`) a C#-modellből készül migrációkkal, a könyvek a második migrációban ISBN-t is kapnak. A régi `konyvtar` adatbázist nem érinti.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

SQL-importra nincs szükség: a program induláskor létrehozza az adatbázist, és lefuttatja a migrációkat a kezdő adatokkal együtt. Borítóképet a kezdő adatok nem tartalmaznak, azokat a „Tallózás…” gombbal lehet hozzáadni.

Más szervernél a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

> Minden EF Core csomag 9.0.x legyen a Pomelo 9.0.0 mellett. A NuGet-kezelőben ne frissítsd őket 10-esre.

## Migrációk parancssorból

A `Konyvtar` mappában (a `.csproj` mellett) kiadva, futó MySQL mellett:

```
dotnet tool install --global dotnet-ef --version 9.0.23

dotnet ef migrations list           # a migrációk és állapotuk
dotnet ef database update           # az adatbázis a legfrissebb migrációig
dotnet ef database update Kezdeti   # visszalépés az első migrációra (az Isbn oszlop törlődik)
dotnet ef migrations script         # a migrációk SQL-szkriptként
```

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| `AsNoTracking` | `Konyv.Betoltes`, `Kereses`, `EgyKonyv` | 1. |
| SQL naplózása | `KonyvtarContext.OnConfiguring` | 2. |
| `Find` és `SetValues` | `Konyv.Modositas` | 3. |
| `ExecuteDelete`, `ExecuteUpdate` | `Konyv.Torles`, `KolcsonzesAtiras` | 4. |
| Explicit tranzakció | `Konyv.Kolcsonzes` | 5. |
| Code First modell, `Restrict`, `HasData` | `KonyvtarContext.OnModelCreating` | 6., 7. |
| Migrációk: `Kezdeti`, `IsbnHozzaadasa` | `Migrations` mappa, `MainWindow.Window_Loaded` | 8., 9. |

## Fájlok

- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring
- `Konyvtar/KonyvtarContext.cs` – a DbContext és a modell beállításai
- `Konyvtar/Konyv.cs`, `Konyvtar/Mufaj.cs` – entitások és adatelérés
- `Konyvtar/Migrations/` – migrációk (az EF Core generálta)
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak: szűrés, gombok, összesítők
- `Konyvtar/KonyvWindow.xaml(.cs)` – új könyv és módosítás
- `Konyvtar/KolcsonzesWindow.xaml(.cs)` – több könyv kölcsönzése
- `Konyvtar/Icons/` – a gombok ikonjai

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
