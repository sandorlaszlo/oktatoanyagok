# Menza – C# alapok mintaprojekt

A „C# alapok” sorozat 22. részének (Queue, Stack, HashSet) teljes, futtatható példája: egy ebédidő szimulációja körökre bontva.

## Indítás

A `Menza/Menza.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
A véletlen fix kezdőértékkel indul (`new Random(3)`), ezért minden futás egyforma. A szám elhagyásával minden futás más lesz.

## Melyik gyűjtemény mire való?

| Gyűjtemény | Mit tárol? |
|---|---|
| `Queue<Diak>` | a várakozók, és az asztalnál ülők (aki előbb ült le, előbb végez) |
| `Stack<int>` | a tiszta tálcák halma |
| `HashSet<string>` | akik ma már ebédeltek |
