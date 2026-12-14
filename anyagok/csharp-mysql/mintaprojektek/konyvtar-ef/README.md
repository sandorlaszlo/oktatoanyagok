# Könyvtár – C# WPF + Entity Framework Core mintaprojekt

A „C# és MySQL: Entity Framework Core alapok” jegyzet teljes, futtatható példája. Ugyanaz az alkalmazás és ugyanaz az adatbázis, mint a `konyvtar` és a `konyvtar-dapper` mintaprojektben, de az adatelérés Entity Framework Core-ral készült (Pomelo szolgáltató, EF Core 9).

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. phpMyAdmin (http://localhost/phpmyadmin) → **Importálás** → `konyvtar.sql`.
   (Ugyanaz az adatbázis, mint az 1–2. rész mintaprojektjéé; ha már importálva van, ez a lépés kihagyható.)
3. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban, majd futtatás (F5).
   A NuGet-csomagokat (**Pomelo.EntityFrameworkCore.MySql 9.0.0**, **Microsoft.EntityFrameworkCore.Relational 9.0.23**) a Visual Studio az első fordításkor letölti.

Ha nem helyi XAMPP-ot használunk, a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

> Minden EF Core csomag 9.0.x legyen! A Pomelo 9.0.0 nem működik a 10-es EF Core-ral, ezért a NuGet-kezelőben ne frissítsük őket 10-esre.

## Mit mutat be?

| Funkció | Hol van? | Jegyzet fejezet |
|---|---|---|
| Entitások, navigációs tulajdonságok, `[NotMapped]` | `Konyv`, `Mufaj` | 3. |
| DbContext: `UseMySql`, `ServerVersion.AutoDetect`, `ToTable`, `HasPrecision` | `KonyvtarContext` | 4. |
| Betöltés `Include`-dal (LEFT JOIN) | `Konyv.Betoltes()` | 6., 7. |
| Keresés: lépésenként épülő `IQueryable`, `Contains` → `LIKE` | `Konyv.Kereses()` | 8. |
| Összesítők: `Count`, `Sum`; vetítés `Select`-tel | `Konyv.Darabszam()`, `Osszertek()`, `Mufaj.DarabMufajonkent()` | 9. |
| Beszúrás: `Add` + `SaveChanges`, visszaolvasás | `Konyv.Beszuras()` | 10. |
| Módosítás: `Update`; a másolat `Mufaj` nélkül | `Konyv.Modositas()`, `Konyv.Masolat()` | 11. |
| Törlés: `Remove`; egy oszlop: `Find` + átírás | `Konyv.Torles()`, `Visszahozas()` | 12. |
| Tranzakció: egy `SaveChanges` | `Konyv.Kolcsonzes()` | 13. |

## Mi változott a Dapperes mintaprojekthez képest?

- `Konyvtar.csproj`: a Dapper és a MySql.Data helyett a Pomelo és az EF Core 9.
- Új fájl: `KonyvtarContext.cs`.
- `Konyv.cs`, `Mufaj.cs`: navigációs tulajdonságok; az SQL helyett LINQ, `Add`, `Update`, `Remove`, `SaveChanges`. A `MufajNev` a betöltött `Mufaj` nevét adja.
- A felület (`.xaml` fájlok, `MainWindow.xaml.cs`, `KonyvWindow`) változatlan, csak az ablak címe más.

## Fájlok

- `konyvtar.sql` – adatbázis, táblák, mintaadatok
- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring
- `Konyvtar/KonyvtarContext.cs` – a DbContext
- `Konyvtar/Konyv.cs` – entitás és a könyvek adatelérése EF Core-ral
- `Konyvtar/Mufaj.cs` – entitás és a műfajok adatelérése, `MufajDarab` segédosztály
- `Konyvtar/MainWindow.xaml(.cs)` – főablak: lista, keresés, gombok, összesítők
- `Konyvtar/KonyvWindow.xaml(.cs)` – új / módosított könyv adatai
