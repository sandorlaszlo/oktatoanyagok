# Könyvtár-katalógus stílusokkal – C# WPF mintaprojekt

A „C# WPF” sorozat 17. részének (Stílusok és erőforrások) futtatható példája: a 16. rész katalógusa, ugyanazzal a működéssel, de a kinézet az `App.xaml` erőforrásaiban és stílusaiban van, és az ablak sötét témára váltható.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Az adatfájl (`konyvtar.json`) ugyanaz, mint a 10–16. részben; ez a program csak olvassa.

## Mit mutat be?

| Rész | Megoldás | Hol van? |
|---|---|---|
| színek | `SolidColorBrush` erőforrások, `DynamicResource`-szal hivatkozva | `App.xaml` |
| névtelen stílusok | `Button` (kurzor, egér fölött félkövér sötétkék felirat: trigger), `CheckBox`, `DataGrid` (színek, csak olvasható, oszlopfejlécek) | `App.xaml` |
| kulcsos stílusok | `SzuroFelirat` és a rá `BasedOn`-nal épülő `ElsoSzuroFelirat`, `Cimsor`, `Szoveg`, `Panel` | `App.xaml`, `MainWindow.xaml` |
| kártyák | `Kartya` (a `Panel`-re épül, egér fölött kiemelt keret), `KartyaKolcsonzott`, szövegstílusok; a kód `FindResource`-szal választ | `App.xaml`, `KartyaKeszites()` |
| témaváltás | `Application.Current.Resources["…"] = új ecset` | `Tema_Valtozott()` |
| helyi érték elsőbbsége | a `chkSotet` saját `Foreground="White"`-ja erősebb a `CheckBox`-stílusnál | `MainWindow.xaml` |

## Fájlok

- `Konyvtar/App.xaml` – erőforrások és stílusok
- `Konyvtar/konyvtar.json`, `Konyvtar/Modell.cs`, `Konyvtar/KonyvSor.cs` – a 16. részből
- `Konyvtar/MainWindow.xaml(.cs)` – a felület, a lekérdezések és a témaváltás
