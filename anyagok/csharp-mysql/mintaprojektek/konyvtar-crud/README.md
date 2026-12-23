# Könyvtár (teljes CRUD JSON-nal) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 4. részének (Teljes CRUD JSON-nal) teljes, futtatható példája: nyilvántartó program kereséssel, szűréssel, felvétellel, módosítással, törléssel, kölcsönzéssel, összesítőkkel és borítóképekkel. A 7. rész MySQL-es változata ugyanerre a felépítésre épül.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Adatbázis nem kell hozzá.

Az adatfájl (`konyvek.json`) a 3. rész adatait tartalmazza, hét könyvnél borítóképpel (Base64 szövegként). A program minden változás után a kimeneti mappába menti vissza.

Kipróbáláshoz a `boritok` mappában két további kép van: az *Abigél* és *Az arany ember* módosításakor a „Tallózás…” gombbal adhatók hozzá. A borítók a jegyzethez rajzolt minták.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| Szűrés, rendezés, összesítők egy helyen | `MainWindow.Frissites` | 2., 4. |
| Teljes és látható lista | `konyvek`, `lathato` | 2. |
| Műfajlista az adatokból | `MufajokFrissitese` | 2. |
| Mentés minden változás után | `MentesEsFrissites` | 3. |
| Kép Base64-ként, `BitmapImage` | `Konyv.Borito`, `BoritoKep`, `KepBetoltes` | 5. |
| Kép kiválasztása, hibás fájl kezelése | `KonyvWindow.btnBorito_Click` | 5. |

## Fájlok

- `Konyvtar/konyvek.json`, `Konyvtar/Konyv.cs` – adatok és modell
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak
- `Konyvtar/KonyvWindow.xaml(.cs)` – a szerkesztőablak
- `Konyvtar/Icons/` – a gombok ikonjai
- `boritok/` – két kép a kipróbáláshoz

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
