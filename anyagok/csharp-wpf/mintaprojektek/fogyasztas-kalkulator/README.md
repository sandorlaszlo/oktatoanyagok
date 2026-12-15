# Fogyasztás-kalkulátor – C# WPF mintaprojekt

A „C# WPF” sorozat 5. részének (Szövegbevitel és ellenőrzés) teljes, futtatható példája: átlagfogyasztás és útköltség számítása, a beírt adatok teljes ellenőrzésével.

## Indítás

A `Fogyasztas/Fogyasztas.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített WPF-könyvtárait használja.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Szám beolvasása: TryParse, vessző és pont is | `TizedesTortOlvasasa()` |
| Ellenőrzés: kötelező, szám, tartomány | `MezoEllenorzese()` |
| Minden hiba egyszerre, piros keret, fókusz | `HibasMezo()`, `tbkHibak` |
| A piros keret eltűnik gépeléskor (ClearValue) | `Mezo_TextChanged` |
| Csak számjegy és tizedesjel írható be | `Szam_PreviewTextInput` |
| Eredmény Run elemekben, megerősítés MessageBoxszal | `runFogyasztas` …, `btnTorles_Click` |

## Fájlok

- `Fogyasztas/MainWindow.xaml` – a felület
- `Fogyasztas/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
