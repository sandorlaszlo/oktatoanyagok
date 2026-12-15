# Mozijegy – C# WPF mintaprojekt

A „C# WPF” sorozat 6. részének (Választó vezérlők) teljes, futtatható példája: mozijegy-foglalás filmmel, időponttal, kedvezménnyel, jegyszámmal és dátummal, élő összesítéssel.

## Indítás

A `Mozijegy/Mozijegy.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített WPF-könyvtárait használja.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| ComboBox, az ár a Tag-ben | `cboFilm` |
| RadioButton-csoport | `KivalasztottIdopont()` |
| CheckBox (bool?) | diákjegy |
| Slider egész lépésekkel | `sldDarab` |
| DatePicker (DateTime?) | `dtpDatum` |
| Egy összesítő minden változásra, IsLoaded-védelem | `Valtozas`, `Osszesites()`, `Window_Loaded` |

## Fájlok

- `Mozijegy/MainWindow.xaml` – a felület
- `Mozijegy/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
