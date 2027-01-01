# A büfé heti forgalma – C# alapok mintaprojekt

A „C# alapok” sorozat 20. részének (Dictionary és statisztika) teljes, futtatható példája: eladások beolvasása fájlból, statisztika áruk és napok szerint, összesítő mentése.

## Indítás

A `BufeForgalom/BufeForgalom.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**. Az `osszesito.csv` a `bin\Debug\net10.0` mappában jön létre.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Összegzés kulcsonként | `Bufe.DarabAruSzerint`, `BevetelAruSzerint`, `BevetelNapSzerint` |
| Maximum keresése szótárban | `Program.Legnagyobb` |
| Két szótár összekapcsolása azonos kulcsokkal | `Bufe.OsszesitoMentese` |
