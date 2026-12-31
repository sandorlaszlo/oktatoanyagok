# Rollerflotta – C# alapok mintaprojekt

A „C# alapok” sorozat 17. részének (Tulajdonságok) teljes, futtatható példája: elektromos rollerek bérlése, leadása és töltése.

## Indítás

A `Rollerflotta/Rollerflotta.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.

## Mit mutat be?

| Tulajdonság | Fajtája |
|---|---|
| `Kod` | `{ get; }`: a létrehozás után nem változhat |
| `Toltottseg`, `Berelve` | `{ get; private set; }`: csak az osztály metódusai írhatják |
| `Hatotav`, `Berelheto` | számított, nincs mögötte tárolt adat |
