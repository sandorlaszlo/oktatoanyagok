# Teendőlista – C# WPF mintaprojekt

A „C# WPF” sorozat 7. részének (Listák kezelése kódból) teljes, futtatható példája: teendők felvétele, kész listába mozgatása, sorrendezése, törlése és rendezése.

## Indítás

A `Teendolista/Teendolista.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített WPF-könyvtárait használja.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Items: Add, Insert, RemoveAt, Contains | `btnHozzaad_Click`, `Mozgat()` |
| Mozgatás két lista között, több kijelölt elemmel | `Athelyez()` |
| Törlés hátulról, megerősítéssel, Delete billentyűre | `Torles()`, `Lista_KeyDown` |
| Rendezés List<string>-gel | `btnRendezes_Click` |
| Dupla kattintás egy elemen | `lbxTeendok_MouseDoubleClick` |
| A gombok állapota egy helyen | `FrissitFelulet()` |

## Fájlok

- `Teendolista/MainWindow.xaml` – a felület
- `Teendolista/MainWindow.xaml.cs` – a működés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`, `.csproj`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
