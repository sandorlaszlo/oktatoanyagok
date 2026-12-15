# Memóriajáték – C# WPF mintaprojekt

A „C# WPF” sorozat 8. részének (Vezérlők létrehozása kódból) teljes, futtatható példája: memóriajáték, amelynek a tábláját és kártyáit a program kódból hozza létre a választott méretben.

## Indítás

A `Memoria/Memoria.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített WPF-könyvtárait használja.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Sorok és oszlopok kódból | `UjJatek()` |
| Gombok létrehozása objektum-inicializálóval, Grid.SetRow/SetColumn | `UjJatek()` |
| Esemény hozzárendelése kódból (+=) | `Kartya_Click` |
| A régi tábla törlése, az új gombok felvétele: Children.Clear, Children.Add | `UjJatek()` |
| Adat a gombban: Tag (a kártya rejtett jele) | `UjJatek()`, `Felfordit()`, `Kartya_Click` |
| Várakozás a felület megakasztása nélkül (async, await Task.Delay) | `Kartya_Click` |

## Fájlok

- `Memoria/MainWindow.xaml` – a felület
- `Memoria/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
