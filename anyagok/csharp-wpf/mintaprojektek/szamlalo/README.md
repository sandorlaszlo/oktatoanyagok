# Számláló – C# WPF mintaprojekt

A „C# WPF” sorozat 1. részének (Az első WPF ablak) teljes, futtatható példája: egy gomb, amely számolja a kattintásokat, és egy másik, amely lenullázza.

## Indítás

A `Szamlalo/Szamlalo.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített WPF-könyvtárait használja.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Az ablak tulajdonságai (cím, méret, középre, nem méretezhető) | `MainWindow.xaml` – `<Window>` |
| Vezérlők névvel: Label, Button | `lblSzamlalo`, `btnKattints`, `btnNullazas` |
| Click esemény és eseménykezelő | `btnKattints_Click`, `btnNullazas_Click` |
| Mező: az érték megmarad két kattintás között | `kattintasok` |
| A kiírás egy helyen | `KiirSzamlalo()` |

## Fájlok

- `Szamlalo/MainWindow.xaml` – a felület
- `Szamlalo/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
