# Könyvtár (értesítésekkel) – C# WPF mintaprojekt

A „Haladó C# WPF és MySQL” sorozat 5. részének (Értesítés a változásról) teljes, futtatható példája. Kívülről ugyanaz a nyilvántartó, mint a 4. részben (`konyvtar-crud`), belül viszont a könyvek és a lista maguk értesítik a felületet a változásokról.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Adatbázis nem kell hozzá.

Az adatfájl (`konyvek.json`) ugyanaz, mint a 4. részben; a program minden változás után a kimeneti mappába menti vissza.

## Mit mutat be?

| Téma | Hol van? | Jegyzet szakasz |
|---|---|---|
| `INotifyPropertyChanged`, közös ősosztály | `Ertesito.cs` | 2–3. |
| Tulajdonságok értesítéssel, `field` kulcsszó | `Konyv.cs` | 3. |
| Függő tulajdonságok | `Konyv.Kolcsonozve`, `Konyv.Borito` | 4. |
| `ObservableCollection` | `MainWindow.konyvek` | 5. |
| Szűrés és rendezés nézettel (`ICollectionView`) | `MainWindow.nezet`, `Megfelel` | 6. |

## Mi változott a 4. részhez képest?

- Új fájl: `Ertesito.cs`. A `Konyv` ebből származik.
- `MainWindow.xaml.cs`: nincs `Frissites`, helyette nézet; az `ItemsSource` csak induláskor kap értéket.
- `KonyvWindow`: a borító előnézete kötéssel frissül, a `BoritoFrissites` metódus elmaradt.

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a „WPF Application” sablonból való, változatlanul.
