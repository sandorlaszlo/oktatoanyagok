# Okosotthon – C# OOP mintaprojekt

A „C# OOP” sorozat 3. részének (Öröklődés) teljes, futtatható példája: lámpa, termosztát és robotporszívó egy közös listában.

## Indítás

A `OkosOtthon/OkosOtthon.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Fájlok

| Fájl | Szerepe |
|---|---|
| `Eszkoz.cs` | ősosztály: név, helyiség, kapcsolás; `protected` konstruktor és `protected set` |
| `Lampa.cs`, `Termosztat.cs`, `Porszivo.cs` | leszármazottak: `base(...)`, saját tagok, `base.ToString()` |
| `OtthonKozpont.cs` | kezelőosztály, `List<Eszkoz>`: nem tudja, hányféle eszköz létezik |
| `Program.cs` | menü, bekérés, hibakezelés |

Tört számot magyar Windowson vesszővel kell beírni (pl. `23,5`).
