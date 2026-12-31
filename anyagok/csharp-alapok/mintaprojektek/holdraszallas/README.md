# Holdraszállás – C# alapok mintaprojekt

A „C# alapok” sorozat 7. részének (A while ciklus és az ellenőrzött bekérés) teljes, futtatható példája: szöveges játék, amelyben a hajtómű adagolásával kell épségben leszállni a Holdon.

## Indítás

A `Holdraszallas/Holdraszallas.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Játékszabály

Az űrhajó 100 m magasról indul, 10 m/s sebességgel süllyed. Minden másodpercben 0–5 egység üzemanyagot lehet elégetni, összesen 26 van. Legfeljebb 3 m/s sebességgel sikeres a leszállás.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| `while`: előre nem tudjuk, hány kör lesz | a játék ciklusa, `magassag > 0` |
| Ellenőrzött bekérés: `do-while` és `int.TryParse` | az égetés bekérése |
| Állandók | a `Main` eleje |
