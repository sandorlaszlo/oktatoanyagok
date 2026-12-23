# Könyvtár (EF Core) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 9. részének (Entity Framework Core alapok) teljes, futtatható példája. Ugyanaz a program és ugyanaz az adatbázis, mint a 7–8. részben, de az SQL-t az EF Core készíti.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. phpMyAdmin (http://localhost/phpmyadmin), **Importálás**, `konyvtar.sql`. A szkript létrehozza és feltölti a `konyvtar` adatbázist. Újra importálva az eredeti adatok térnek vissza.
3. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. A NuGet-csomagokat a Visual Studio az első fordításkor letölti.

Más szervernél a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

> Minden EF Core csomag 9.0.x legyen a Pomelo 9.0.0 mellett. A NuGet-kezelőben ne frissítsd őket 10-esre.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| Entitások, navigációs tulajdonság | `Konyv`, `Mufaj` | 3. |
| DbContext | `KonyvtarContext` | 4. |
| Lekérdezés, `Include` | `Konyv.Betoltes`, `EgyKonyv` | 5., 6. |
| Keresés lépésenként | `Konyv.Kereses` | 7. |
| Összesítők, vetítés | `Konyv.Darabszam`, `Mufaj.DarabMufajonkent` | 8. |
| Mentés | `Konyv.Beszuras`, `Modositas`, `Torles`, `KolcsonzesAtiras` | 9. |
| Másolat `Mufaj` nélkül | `Konyv.Masolat` | 10. |
| Egy `SaveChanges`, egy tranzakció | `Konyv.Kolcsonzes` | 11. |

## Fájlok

- `konyvtar.sql` – adatbázis, táblák, mintaadatok (ugyanaz, mint a 7. részben)
- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring
- `Konyvtar/KonyvtarContext.cs` – a DbContext
- `Konyvtar/Konyv.cs`, `Konyvtar/Mufaj.cs` – entitások és adatelérés
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak: szűrés, gombok, összesítők
- `Konyvtar/KonyvWindow.xaml(.cs)` – új könyv és módosítás
- `Konyvtar/KolcsonzesWindow.xaml(.cs)` – több könyv kölcsönzése
- `Konyvtar/Icons/` – a gombok ikonjai

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
