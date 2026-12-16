# Könyvtár (könyvek szerkesztése) – C# WPF mintaprojekt

A „C# WPF” sorozat 11. részének (Adatok módosítása) teljes, futtatható példája: a könyvtár könyveit fel lehet venni, módosítani és törölni, és a program minden változás után visszamenti a JSON-fájlt. Más fájl is megnyitható, és az adatok más néven is menthetők.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

Az adatfájl (`konyvtar.json`) ugyanaz, mint a 10. részben: 10 olvasó, 32 könyv, a könyvekben a kölcsönzésekkel. A fordítás a program mellé másolja (Copy if newer), a program oda menti vissza (`bin\Debug\net10.0-windows\konyvtar.json`). A kölcsönzéseket ez a program nem szerkeszti, de megtartja: a mentés után is a fájlban maradnak.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Az űrlap ellenőrzése, a hibák egy listában | `Ellenorzes()` |
| Új azonosító: a legnagyobb + 1, ciklussal | `KovetkezoId()` |
| Felvétel és módosítás egy gombbal (van-e kijelölt elem) | `btnMentes_Click` |
| Módosítás referencián át: a listában lévő objektumot írjuk át | `btnMentes_Click` |
| Törlés megerősítéssel (Igen/Nem), a kölcsönzött könyv nem törölhető | `btnTorles_Click` |
| A lista frissítése a változás után: `Items.Refresh()` | `btnMentes_Click`, `btnTorles_Click` |
| Mentés minden változás után | `Mentes()` |
| Fájl megnyitása: `OpenFileDialog`, új adatoknál az `ItemsSource` újra | `btnMegnyitas_Click`, `Megjelenites()` |
| Mentés másként: `SaveFileDialog` | `btnMentesMaskent_Click` |
| Szerkeszthető ComboBox (`IsEditable`) a műfajokhoz | `MainWindow.xaml`, `Mufajok()` |

## Fájlok

- `Konyvtar/konyvtar.json` – az adatok
- `Konyvtar/Modell.cs` – az osztályok (változatlanul a 10. részből)
- `Konyvtar/MainWindow.xaml` – a felület
- `Konyvtar/MainWindow.xaml.cs` – betöltés, űrlap, felvétel, módosítás, törlés, mentés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
