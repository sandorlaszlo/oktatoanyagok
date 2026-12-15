# Receptgyűjtemény – C# WPF mintaprojekt

A „C# WPF” sorozat 4. részének (Elrendezés II) teljes, futtatható példája: egy receptgyűjtemény ablaka fejléccel, állapotsorral, listával és görgethető recepttel.

## Indítás

A `Receptek/Receptek.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített WPF-könyvtárait használja.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| DockPanel: fejléc, állapotsor, oldalsáv, kitöltő tartalom | `MainWindow.xaml` |
| StackPanel vízszintesen (fejléc gombjai) | `MainWindow.xaml` – fejléc |
| WrapPanel: címkék, amelyek sort törnek | `MainWindow.xaml` – címkék |
| ScrollViewer görgetéshez | `svrRecept` |
| Öröklődő betűméret kódból | `BetumeretAlkalmazasa()` |

## Fájlok

- `Receptek/MainWindow.xaml` – a felület
- `Receptek/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
