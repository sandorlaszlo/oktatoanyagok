# Könyvtár (MySQL alapok) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 6. részének (MySQL: kapcsolat és CRUD) teljes, futtatható példája: a könyvek listája, felvétel, módosítás, törlés és kölcsönzés MySQL-adatbázissal. A műfajokkal és a borítókkal ez a program még nem foglalkozik, azok a 7. részben jönnek.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. phpMyAdmin (http://localhost/phpmyadmin), **Importálás**, `konyvtar.sql`. A szkript létrehozza és feltölti a `konyvtar` adatbázist. Újra importálva az eredeti adatok térnek vissza.
3. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. A NuGet-csomagokat a Visual Studio az első fordításkor letölti.

Más szervernél a kapcsolati sztringet a `Konyv.cs` fájlban kell átírni.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| Kapcsolati sztring | `Konyv.ConnectionString` | 4. |
| SELECT, sorból objektum | `Konyv.Betoltes`, a readert váró konstruktor | 5. |
| INSERT, UPDATE, DELETE, visszaolvasás | `Konyv.Beszuras`, `Modositas`, `Torles`, `KolcsonzesAtiras`, `EgyKonyv` | 6. |
| Egyetlen érték | `Konyv.Darabszam`, `KolcsonzottDarab`, `Osszertek` | 7. |
| Paraméterek, `NULL` | minden módosító metódus | 8., 10. |
| Hibakezelés, 1062-es hiba | `MainWindow.AdatbazisHiba` | 11. |

## Fájlok

- `konyvtar.sql` – adatbázis, táblák, mintaadatok
- `Konyvtar/Konyv.cs` – modell és adatelérés
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak
- `Konyvtar/KonyvWindow.xaml(.cs)` – a szerkesztőablak
- `Konyvtar/Icons/` – a gombok ikonjai

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
