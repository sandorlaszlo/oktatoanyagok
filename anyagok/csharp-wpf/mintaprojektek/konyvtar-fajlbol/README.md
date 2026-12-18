# Könyvtár (adatok fájlból) – C# WPF mintaprojekt

A „C# WPF” sorozat 9. részének (Adatok fájlból és megjelenítésük) teljes, futtatható példája: a könyvtár állományát egy szövegfájlból olvassa be, és listában, részletes nézetben és táblázatban (DataGrid) mutatja meg.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a projekt csak a .NET beépített könyvtárait használja.

Az adatfájl (`konyvek.txt`) a projekt része; a fordítás a program mellé másolja (Properties → Copy to Output Directory: **Copy if newer**).

## Az adatállomány

`konyvek.txt`: 32 könyv, soronként egy, pontosvesszővel tagolva, az első sor a fejléc.

```text
Id;Cim;Szerzo;Mufaj;KiadasEve;Oldalszam;Ar;Kolcsonozve
1;Egri csillagok;Gárdonyi Géza;történelmi;1899;624;3990;igen
```

A sorozat 9–18. része ugyanezzel a könyvtárral dolgozik (a 10. résztől JSON-ban).

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Modellosztály tulajdonságokkal, egy sor feldolgozása (Split, int.Parse) | `Konyv.cs` – konstruktor |
| A listában megjelenő szöveg | `Konyv.ToString()` |
| Beolvasás a Loaded eseményben | `Window_Loaded`, `Beolvasas()` |
| Hibakezelés: hiányzó vagy foglalt fájl, hibás sor kihagyása | `Beolvasas()` |
| Lista feltöltése egyszerre: ItemsSource | `Window_Loaded` |
| A kiválasztott elem: SelectedItem is Konyv | `lbxKonyvek_SelectionChanged` |
| DataGrid automatikus oszlopokkal, magyar fejlécek, rejtett Id | `dgrKonyvek_AutoGeneratingColumn` |

A hibakezelés kipróbálása: a Visual Studióban nyisd meg a `konyvek.txt`-t, egy sorából törölj egy adatot, vagy írj betűt egy szám helyére, és futtasd a programot (a módosított fájl újra a program mellé másolódik). Az állapotsor kiírja a hibás sorok számát. Utána állítsd vissza a sort.

## Fájlok

- `Konyvtar/konyvek.txt` – az adatok
- `Konyvtar/Konyv.cs` – a modellosztály
- `Konyvtar/MainWindow.xaml` – a felület
- `Konyvtar/MainWindow.xaml.cs` – a beolvasás és a megjelenítés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
