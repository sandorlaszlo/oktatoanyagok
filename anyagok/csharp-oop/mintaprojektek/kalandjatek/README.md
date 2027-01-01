# Kalandjáték – C# OOP mintaprojekt

A „C# OOP” sorozat 9. részének (Záró projekt: kalandjáték) teljes, futtatható példája: szöveges kalandjáték a konzolon. A hősnek el kell hoznia a Holdkövet egy barlangból, ahol óriáspatkány, csontváz és sárkány várja.

## Indítás

A `Kalandjatek/Kalandjatek.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Targy.cs`, `Kincs.cs`, `Kulcs.cs`, `Fegyver.cs`, `Gyogyital.cs`, `IHasznalhato.cs` | a tárgyak, és amelyiket használni is lehet |
| `Tarolo.cs` | generikus tároló: a hős táskája és a helyszínek padlója |
| `Leny.cs`, `Hos.cs` | közös életerő-kezelés, a hős fegyvere és táskája |
| `Ellenfel.cs`, `Patkany.cs`, `Csontvaz.cs`, `Sarkany.cs` | sablonmetódus és három különböző viselkedés |
| `Irany.cs`, `Iranyok.cs`, `Helyszin.cs`, `Palya.cs` | a térkép |
| `IParancs.cs`, `Nezd.cs`, `Menj.cs`, `Vedd.cs`, `Hasznald.cs`, `Tamadj.cs`, `TaskaMutat.cs`, `Segitseg.cs`, `Kilepes.cs` | minden parancs külön osztály |
| `Jatek.cs`, `Allapot.cs`, `IKocka.cs`, `IgaziKocka.cs` | a játék menete, konzol nélkül, cserélhető kockával |
| `Szoveg.cs` | a beírt szavak felismerése ékezet nélkül is |
| `Program.cs` | név, beolvasás, kiírás |

A parancsokat elég az első két betűjükkel beírni, és ékezet nélkül is jók (pl. `me eszak`). A jegyzetben a játék böngészőben is kipróbálható.
