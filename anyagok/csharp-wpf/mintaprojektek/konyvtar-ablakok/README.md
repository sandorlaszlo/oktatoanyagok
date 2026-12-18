# Könyvtár (több ablak) – C# WPF mintaprojekt

A „C# WPF” sorozat 12. részének (Több ablak) teljes, futtatható példája. A 11. rész könyvszerkesztője, de az űrlap most egy külön párbeszédablakban van; a törlést egy saját gombfeliratú kérdőablak erősíti meg; a kölcsönzött könyvek listája pedig egy nem modális ablakban, a főablak mellett is nyitva maradhat.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

Az adatfájl (`konyvtar.json`) ugyanaz, mint a 10–11. részben (Copy if newer); a program a kimeneti mappába menti vissza. A kölcsönzések ablaka a mai dátumhoz számolja, hány napja van kint egy könyv, és 21 napnál többet késésnek jelez: a mintaadatok 2026 őszi kölcsönzései később mind késésben lesznek.

## Ablakok

| Ablak | Megnyitás | Mire való? |
|---|---|---|
| `MainWindow` | indításkor | a könyvek listája; Új könyv…, Szerkesztés… (dupla kattintással is), Törlés |
| `KonyvWindow` | `ShowDialog()` – modális | egy könyv adatai; a kapott könyvet csak a Mentés gombra írja át (`DialogResult = true`) |
| `KerdesWindow` | `ShowDialog()` – modális | kérdés saját gombfeliratokkal; `KerdesWindow.Kerdez(…)` → `bool` |
| `KolcsonzesekWindow` | `Show()` – nem modális | a kint lévő könyvek; egyszerre egy példány, a főablak minden változás után frissíti |

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Új ablak példányosítása, `Owner`, `ShowDialog() == true` | `btnUj_Click`, `Szerkesztes()` |
| Adatátadás a konstruktorban (a könyv és a műfajok listája) | `KonyvWindow(Konyv, List<string>)` |
| Mentés / Mégse: `DialogResult`, `IsDefault`, `IsCancel` | `KonyvWindow.xaml`, `btnMentes_Click` |
| Ablak-beállítások: `WindowStartupLocation="CenterOwner"`, `SizeToContent`, `ResizeMode`, `ShowInTaskbar` | `KonyvWindow.xaml`, `KerdesWindow.xaml` |
| Saját kérdőablak statikus metódussal | `KerdesWindow.Kerdez` |
| Nem modális ablak: `Show()`, egy példány, `Activate()`, `Closed` esemény | `btnKolcsonzesek_Click`, `KolcsonzesekAblak_Closed` |
| Két ablak ugyanazokkal az adatokkal (referencia), frissítés a főablakból | `KolcsonzesekWindow.Frissites`, `Valtozott()` |

## Fájlok

- `Konyvtar/konyvtar.json`, `Konyvtar/Modell.cs` – változatlanul a 10. részből
- `Konyvtar/MainWindow.xaml(.cs)` – a főablak
- `Konyvtar/KonyvWindow.xaml(.cs)` – a szerkesztő párbeszédablak
- `Konyvtar/KerdesWindow.xaml(.cs)` – a kérdőablak
- `Konyvtar/KolcsonzesekWindow.xaml(.cs)` – a kölcsönzött könyvek ablaka

Új ablak Visual Studióban: *Project → Add Window… (WPF)*, vagy a projektre jobb gombbal *Add → Window (WPF)…*.
A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
