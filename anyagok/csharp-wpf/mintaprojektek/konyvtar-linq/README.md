# Könyvtár (tételek ciklussal és LINQ-kal) – C# WPF mintaprojekt

A „C# WPF” sorozat 13. részének (Lambda és a LINQ alapjai) futtatható példája: a programozási tételek a könyvtár adatain, mindegyik kétféleképpen – hagyományos ciklussal és LINQ-kal –, a két eredmény egymás mellett, és a program ellenőrzi, hogy egyeznek-e.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Bal oldalon a tétel kiválasztása, alatta a paraméterek (műfaj, szerző, év, ár, keresett szöveg) és a Futtatás gomb (Enter).

Az adatfájl (`konyvtar.json`) ugyanaz, mint a 10–12. részben; ez a program csak olvassa.

## Mit mutat be?

| Tétel | Ciklussal | LINQ-kal |
|---|---|---|
| Összegzés | `osszeg += k.Ar` | `Sum(k => k.Ar)`, `Average(k => k.Oldalszam)` |
| Megszámlálás | `if (…) db++` | `Count(k => k.Mufaj == mufaj)` |
| Eldöntés | `while (i < n && !(…)) i++` | `Any(…)`, `All(…)` |
| Kiválasztás | `while (!(…)) i++` | `First(…)` |
| Keresés | `while` + `i < n` | `FirstOrDefault(…)` (nincs találat: `null`) |
| Szélsőérték | `if (k.Oldalszam > max.Oldalszam) max = k` | `MaxBy(k => k.Oldalszam)` |
| Kiválogatás | `eredmeny.Add(k)` | `Where(…).ToList()` |
| Másolás | `eredmeny.Add($"…")` | `Select(k => $"…").ToList()` |
| Rendezés | minimumkiválasztásos rendezés | `OrderBy(…).ThenBy(…).ToList()` |

A tételpárok a `Tetelek.cs` statikus osztályban vannak, a felület (`MainWindow`) csak meghívja őket és kiírja az eredményt.

## Fájlok

- `Konyvtar/konyvtar.json`, `Konyvtar/Modell.cs` – változatlanul a 10. részből
- `Konyvtar/Tetelek.cs` – a tételek ciklussal és LINQ-kal
- `Konyvtar/MainWindow.xaml(.cs)` – a felület
