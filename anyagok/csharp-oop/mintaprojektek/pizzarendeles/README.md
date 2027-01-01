# Pizzarendelő – C# OOP mintaprojekt

A „C# OOP” sorozat 8. részének (Tervezési elvek) teljes, futtatható példája: ugyanaz a rendelőprogram két felépítésben: egyetlen hosszú metódusként és rövid, cserélhető osztályokkal.

## Indítás

A `PizzaRendeles/PizzaRendeles.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Pizza.cs`, `Meret.cs`, `Tetel.cs` | az étlap egy sora, a méret és a kért tétel az árával |
| `Rendeles.cs` | tételek, részösszeg, levonás, szállítás, fizetendő |
| `IKedvezmeny.cs` | a kedvezmények közös interfésze (Stratégia minta) |
| `NincsKedvezmeny.cs`, `DiakKedvezmeny.cs`, `NegybolEgyIngyen.cs`, `BoldogOra.cs` | egy-egy cserélhető szabály |
| `IOra.cs`, `RendszerOra.cs` | az óra interfész mögött, hogy a boldog óra kipróbálható legyen |
| `Blokk.cs` | a blokk szövege, számolás és konzol nélkül |
| `Program.cs` | étlap, bekérés, kiírás |

A `PizzaRendelesElotte` mappában az átalakítás előtti változat van, saját `.slnx` fájllal. Minden érvényes válaszra ugyanazt írja ki, mint az új. Érdemes mindkettőbe beépíteni ugyanazt az új igényt, és összehasonlítani, hány helyen kellett módosítani.
