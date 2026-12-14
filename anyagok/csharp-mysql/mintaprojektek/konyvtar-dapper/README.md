# Könyvtár – C# WPF + MySQL + Dapper mintaprojekt

A „C# és MySQL: Dapper” jegyzet teljes, futtatható példája. Ugyanaz az alkalmazás, mint a `konyvtar` mintaprojekt, de az adatelérés Dapperrel készült.

## Indítás

1. XAMPP vezérlőpult: a **MySQL** modul indítása.
2. phpMyAdmin (http://localhost/phpmyadmin) → **Importálás** → `konyvtar.sql`.
   A szkript létrehozza a `konyvtar` adatbázist, a `mufajok` és a `konyvek` táblát, és feltölti őket.
   (Ugyanaz az adatbázis, mint az 1. rész mintaprojektjéé; ha már importálva van, ez a lépés kihagyható.)
3. A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban, majd futtatás (F5).
   A **Dapper** és a **MySql.Data** NuGet-csomagot a Visual Studio az első fordításkor letölti.

Ha nem helyi XAMPP-ot használunk, a kapcsolati sztringet az `Adatbazis.cs` fájlban kell átírni.

## Mit mutat be?

| Funkció | Hol van? | Jegyzet fejezet |
|---|---|---|
| Betöltés: `Query<Konyv>` (SELECT + LEFT JOIN, álnév) | `Konyv.Betoltes()` | 3., 6. |
| Egy rekord visszaolvasása: `QuerySingleOrDefault` | `Konyv.EgyKonyv()` | 5., 6. |
| Új könyv, Id a `LAST_INSERT_ID()`-ből: `ExecuteScalar<int>` | `Konyv.Beszuras()` | 6. |
| Módosítás, törlés: `Execute`, paraméter objektumból | `Konyv.Modositas()`, `Torles()`, `Visszahozas()` | 4., 6. |
| NULL kezelése (Megjegyzes, MufajId) külön kód nélkül | `Konyv` tulajdonságai | 7. |
| Keresés és szűrés: dinamikus WHERE `DynamicParameters`-szel | `Konyv.Kereses()` | 8. |
| Egyetlen érték (COUNT, SUM): `ExecuteScalar<T>` | `Konyv.Darabszam()`, `Osszertek()` | 9. |
| GROUP BY eredménye segédosztályba | `Mufaj.DarabMufajonkent()`, `MufajDarab` | 9. |
| Tranzakció: több könyv kölcsönzése egyszerre | `Konyv.Kolcsonzes()` | 11. |

A tranzakció kipróbálása: jelöljön ki Ctrl + kattintással egy szabad és egy már kölcsönzött könyvet,
majd „Kijelöltek kölcsönzése”. A program hibát jelez, és a szabad könyv sem lesz kölcsönözve.

## Mi változott az 1. rész mintaprojektjéhez képest?

- `Konyvtar.csproj`: új csomag, a **Dapper** (a MySql.Data marad).
- `Konyv.cs`, `Mufaj.cs`: a readert váró konstruktorok törölve; a metódusok Dapper-hívásokra cserélve. Az SQL-utasítások változatlanok.
- `Mufaj.cs`: új `MufajDarab` segédosztály a GROUP BY eredményéhez.
- `MainWindow.xaml.cs`: csak az összesítők típusa változott (`long` → `int`).
- A felület (`.xaml` fájlok) és a `KonyvWindow` változatlan.

## Fájlok

- `konyvtar.sql` – adatbázis, táblák, mintaadatok
- `Konyvtar/Adatbazis.cs` – a kapcsolati sztring (egyetlen helyen)
- `Konyvtar/Konyv.cs` – modell és a könyvek adatelérése Dapperrel
- `Konyvtar/Mufaj.cs` – modell és a műfajok adatelérése Dapperrel, `MufajDarab` segédosztály
- `Konyvtar/MainWindow.xaml(.cs)` – főablak: lista, keresés, gombok, összesítők
- `Konyvtar/KonyvWindow.xaml(.cs)` – új / módosított könyv adatai
