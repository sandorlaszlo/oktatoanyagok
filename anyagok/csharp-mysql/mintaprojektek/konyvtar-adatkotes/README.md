# Könyvtár (adatkötés) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 1. részének (Adatkötés alapjai) teljes, futtatható példája: könyvlista, mellette a kijelölt könyv szerkeszthető adatai és egy katalóguscédula. A mezők kitöltését és visszaolvasását kötések végzik.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Adatbázis nem kell hozzá.

Az adatfájl (`konyvek.json`, 12 könyv) a projekt része (Copy if newer); a program a kimeneti mappába menti vissza.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| `DataContext` = kijelölt könyv | `lbxKonyvek_SelectionChanged` | 2–3. |
| TextBox, ComboBox, DatePicker, CheckBox kötése | `MainWindow.xaml`, `grbReszletek` | 5. |
| `UpdateSourceTrigger=PropertyChanged` | `txtCim` | 4. |
| `StringFormat`, `TargetNullValue`, `Language="hu-HU"` | a cédula (`Border`) | 6. |
| Kódból átírt érték, kézi frissítés | `btnAremeles_Click` | 8. |

## Fájlok

- `Konyvtar/konyvek.json` – az adatok
- `Konyvtar/Konyv.cs` – a modell, `Betoltes` és `Mentes` (JSON)
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
