# Könyvtár – C# WPF + MySQL mintaprojekt

A „C# és MySQL: adatbázis-elérés” jegyzet teljes, futtatható példája.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. phpMyAdmin (http://localhost/phpmyadmin) → **Importálás** → `konyvtar.sql`.
   A szkript létrehozza a `konyvtar` adatbázist, a `mufajok` és a `konyvek` táblát, és feltölti őket.
3. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban, majd futtatás (F5).
   A **MySql.Data** NuGet-csomagot a Visual Studio az első fordításkor letölti.

Ha nem helyi XAMPP-ot használunk, a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

## Mit mutat be?

| Funkció | Hol van? | Jegyzet fejezet |
|---|---|---|
| Betöltés (SELECT + LEFT JOIN) | `Konyv.Betoltes()` | 6., 14. |
| Új, módosítás, törlés (INSERT, UPDATE, DELETE) | `Konyv.Beszuras()`, `Modositas()`, `Torles()` | 6. |
| NULL kezelése (Megjegyzes, MufajId) | `Konyv` konstruktor, `Beszuras()` | 10. |
| Keresés és szűrés paraméterrel (LIKE, dinamikus WHERE) | `Konyv.Kereses()` | 13. |
| Egyetlen érték (COUNT, SUM) | `Konyv.Darabszam()`, `Osszertek()` | 7. |
| Két tábla, JOIN, GROUP BY | `Mufaj.Betoltes()`, `Mufaj.DarabMufajonkent()` | 14. |
| Tranzakció: több könyv kölcsönzése egyszerre | `Konyv.Kolcsonzes()` | 15. |
| Lista és adatbázis szinkronban tartása | `MainWindow.xaml.cs` | 11. |

A tranzakció kipróbálása: jelöljön ki Ctrl + kattintással egy szabad és egy már kölcsönzött könyvet,
majd „Kijelöltek kölcsönzése”. A program hibát jelez, és a szabad könyv sem lesz kölcsönözve.

## Fájlok

- `konyvtar.sql` – adatbázis, táblák, mintaadatok
- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring (egyetlen helyen)
- `Konyvtar/Konyv.cs` – modell és a könyvek adatelérése
- `Konyvtar/Mufaj.cs` – modell és a műfajok adatelérése
- `Konyvtar/MainWindow.xaml(.cs)` – főablak: lista, keresés, gombok, összesítők
- `Konyvtar/KonyvWindow.xaml(.cs)` – új / módosított könyv adatai
