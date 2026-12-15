# Névjegykártya – C# WPF mintaprojekt

A „C# WPF” sorozat 2. részének (A XAML nyelv és a megjelenés) teljes, futtatható példája: egy névjegykártya, amelynek a részletei kinyithatók, és sötét módra váltható.

## Indítás

A `Nevjegykartya/Nevjegykartya.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített WPF-könyvtárait használja.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Margin, Padding, igazítás, betűk | `MainWindow.xaml` |
| Border keret és lekerekítés | `brdKartya` |
| Láthatóság: Collapsed ↔ Visible | `btnReszletek_Click` |
| Színek kódból, öröklődő Foreground | `btnSotet_Click` |
| Állapot egy bool mezőben | `sotetMod` |

## Fájlok

- `Nevjegykartya/MainWindow.xaml` – a felület
- `Nevjegykartya/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
