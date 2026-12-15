# Regisztráció és PIN-billentyűzet – C# WPF mintaprojekt

A „C# WPF” sorozat 3. részének (Elrendezés I: a Grid) két teljes, futtatható példája: egy Griddel elrendezett regisztrációs űrlap és egy PIN-kódot bekérő számbillentyűzet.

## Indítás

Két külön projekt, mindkettő külön nyitható meg Visual Studióban (2026, .NET 10):

- `Regisztracio/Regisztracio.slnx` – a regisztrációs űrlap
- `PinBillentyuzet/PinBillentyuzet.slnx` – a PIN-billentyűzet (a helyes kód: `1234`)

Futtatás: **F5**. A projektek csak a .NET beépített WPF-könyvtárait használják.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Sorok és oszlopok: Auto, *, ColumnSpan | `Regisztracio/MainWindow.xaml` |
| Csak egy sor nő az ablakkal | `Regisztracio` – a bemutatkozás sora (`*`) |
| Belső Grid a gombsorhoz, IsDefault, IsCancel | `Regisztracio` – 5. sor |
| Egyforma cellák, RowSpan, ColumnSpan | `PinBillentyuzet/MainWindow.xaml` |
| Egy eseménykezelő több gombhoz: a sender | `PinBillentyuzet` – `Szamjegy_Click` |

## Fájlok

- `Regisztracio/MainWindow.xaml` – a felület
- `Regisztracio/MainWindow.xaml.cs` – a működés
- `PinBillentyuzet/MainWindow.xaml` – a felület
- `PinBillentyuzet/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
