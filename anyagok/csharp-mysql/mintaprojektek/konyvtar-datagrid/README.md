# Könyvtár (DataGrid saját oszlopokkal) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 2. részének (DataGrid saját oszlopokkal) teljes, futtatható példája: a könyvek egy DataGridben, soronként Kölcsönzés / Visszahozás és Törlés gombbal.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Adatbázis nem kell hozzá.

Az adatfájl (`konyvek.json`) ugyanaz, mint az 1. részben (Copy if newer); a program minden változás után a kimeneti mappába menti vissza.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| `DataGridTextColumn`, `DataGridCheckBoxColumn`, `Width`, `StringFormat` | `MainWindow.xaml` | 1–2. |
| Igazítás `ElementStyle`-lal | `Szoveg`, `Szam`, `Pipa` stílus | 2. |
| Gombok a sorokban, `Tag="{Binding}"` | `DataGridTemplateColumn`, `btn…_Click` | 3. |
| Feltételesen látható gomb | `Konyv.KolcsonzesLathato`, `VisszahozasLathato` | 4. |
| Ikonok Resource-ként | `Icons` mappa, `Konyvtar.csproj` | 5. |
| Sorok színezése az adat szerint | `DataGrid.RowStyle`, `DataTrigger` | 6. |

## Fájlok

- `Konyvtar/konyvek.json` – az adatok
- `Konyvtar/Konyv.cs` – a modell, a számított tulajdonságok, `Betoltes` és `Mentes` (JSON)
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak
- `Konyvtar/Icons/` – a gombok ikonjai (32×32 PNG)

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
