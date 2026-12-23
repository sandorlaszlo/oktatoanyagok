# Könyvtár (Dapper) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 8. részének (Dapper) teljes, futtatható példája. Ugyanaz a program és ugyanaz az adatbázis, mint a 7. részben (`konyvtar-mysql`), de az adatelérés Dapperrel készült. Az ablakok fájljai betűre azonosak, csak a `Konyv.cs`, a `Mufaj.cs` és a csomagok listája változott.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. phpMyAdmin (http://localhost/phpmyadmin), **Importálás**, `konyvtar.sql`. A szkript létrehozza és feltölti a `konyvtar` adatbázist. Újra importálva az eredeti adatok térnek vissza.
3. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. A NuGet-csomagokat a Visual Studio az első fordításkor letölti.

Más szervernél a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| Lekérdezés | `Konyv.Betoltes`, `Mufaj.Betoltes` | 3. |
| Egy sor, saját hibaüzenet | `Konyv.EgyKonyv` | 6. |
| INSERT, UPDATE, DELETE objektumból | `Konyv.Beszuras`, `Modositas`, `Torles`, `KolcsonzesAtiras` | 5., 7. |
| Keresés | `Konyv.Kereses` | 8. |
| Összesítők, segédosztály | `Konyv.Osszertek`, `Mufaj.DarabMufajonkent`, `MufajDarab` | 9. |
| Tranzakció | `Konyv.Kolcsonzes` | 10. |

## Fájlok

- `konyvtar.sql` – adatbázis, táblák, mintaadatok (ugyanaz, mint a 7. részben)
- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring
- `Konyvtar/Konyv.cs`, `Konyvtar/Mufaj.cs` – modellek és adatelérés
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak: szűrés, gombok, összesítők
- `Konyvtar/KonyvWindow.xaml(.cs)` – új könyv és módosítás
- `Konyvtar/KolcsonzesWindow.xaml(.cs)` – több könyv kölcsönzése
- `Konyvtar/Icons/` – a gombok ikonjai

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
