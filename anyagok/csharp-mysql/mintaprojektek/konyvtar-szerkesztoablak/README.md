# Könyvtár (szerkesztőablak) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 3. részének (Szerkesztőablak adatkötéssel) teljes, futtatható példája: könyvek táblázata, soronként Módosítás és Törlés gombbal; az új könyv és a módosítás külön ablakban, ellenőrzéssel.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Adatbázis nem kell hozzá.

Az adatfájl (`konyvek.json`) az 1–2. rész adatait tartalmazza, könyvenként egy egyedi leltári számmal kiegészítve (`K-0001`…). A program minden változás után a kimeneti mappába menti vissza.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| Egy ablak új könyvhöz és módosításhoz | `KonyvWindow` konstruktora | 1. |
| Másolat szerkesztése | `Konyv.Masolat()`, `btnModositas_Click` | 2. |
| Csere a listában, új azonosító | `btnModositas_Click`, `btnUj_Click` | 3. |
| Ellenőrzés hibalistával, `GetHasError`, egyediség | `KonyvWindow.Ellenorzes` | 4. |
| Mentés Enterrel (`btnMentes.Focus()`) | `btnMentes_Click` | 4. |
| `Regex.IsMatch` | `KonyvWindow.Ellenorzes` | 5. |

## Fájlok

- `Konyvtar/konyvek.json`, `Konyvtar/Konyv.cs` – adatok és modell
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak
- `Konyvtar/KonyvWindow.xaml(.cs)` – a szerkesztőablak
- `Konyvtar/Icons/` – a gombok ikonjai

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
