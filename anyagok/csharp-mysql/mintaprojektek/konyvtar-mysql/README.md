# Könyvtár (MySQL, teljes program) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 7. részének (MySQL: a teljes program) teljes, futtatható példája: a 4. rész nyilvántartója (`konyvtar-crud`) JSON-fájl helyett MySQL-adatbázissal, két összekapcsolt táblával.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. phpMyAdmin (http://localhost/phpmyadmin), **Importálás**, `konyvtar.sql`. A szkript létrehozza és feltölti a `konyvtar` adatbázist. Újra importálva az eredeti adatok térnek vissza.
3. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. A NuGet-csomagokat a Visual Studio az első fordításkor letölti.

Más szervernél a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| JOIN és a beolvasása | `Konyv.SelectAlap`, a readert váró konstruktor | 2., 3. |
| Műfaj választása azonosítóval | `KonyvWindow`, `cboMufaj` | 4. |
| Lista és adatbázis együtt | `MainWindow.btnUj_Click`, `btnModositas_Click`, `btnTorles_Click` | 5. |
| Keresés SQL-ben | `Konyv.Kereses`, `KolcsonzesWindow` | 6. |
| GROUP BY | `Mufaj.DarabMufajonkent` | 7. |
| Tranzakció | `Konyv.Kolcsonzes`, `KolcsonzesWindow` | 8. |
| Borító `MEDIUMTEXT` oszlopban | `Konyv.Borito`, `KonyvWindow.btnBorito_Click` | 9. |

A tranzakció kipróbálása: indítsd el a programot kétszer, mindkettőben nyisd meg a „Több könyv kölcsönzése…” ablakot. Az egyikben kölcsönözz ki egy könyvet, a másikban jelöld ki ugyanazt egy másikkal együtt.

## Fájlok

- `konyvtar.sql` – adatbázis, táblák, mintaadatok
- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring
- `Konyvtar/Konyv.cs`, `Konyvtar/Mufaj.cs` – modellek és adatelérés
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak: szűrés, gombok, összesítők
- `Konyvtar/KonyvWindow.xaml(.cs)` – új könyv és módosítás
- `Konyvtar/KolcsonzesWindow.xaml(.cs)` – több könyv kölcsönzése
- `Konyvtar/Icons/` – a gombok ikonjai

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
