# Könyvtár (JSON, kölcsönzésekkel) – C# WPF mintaprojekt

A „C# WPF” sorozat 10. részének (JSON: beolvasás és mentés) teljes, futtatható példája: a könyvtár olvasóit, könyveit és a könyvek kölcsönzéseit egy JSON-fájlból olvassa be, kölcsönzéskor és visszahozáskor pedig visszamenti.

## Indítás

A `Konyvtar/Konyvtar.slnx` megnyitása Visual Studióban (2026, .NET 10), majd futtatás: **F5**.
Más nem kell hozzá: a `System.Text.Json` a .NET része, NuGet-csomag nem kell.

Az adatfájl (`konyvtar.json`) a projekt része; a fordítás a program mellé másolja (Copy to Output Directory: **Copy if newer**). A program a mentést is oda, a kimeneti mappába írja (`bin\Debug\net10.0-windows\konyvtar.json`). A projektbeli eredeti fájl nem változik; ha azt módosítod, a következő fordítás felülírja vele a mentett adatokat.

## Az adatállomány

`konyvtar.json`: egy gyökérobjektum két listával: 10 olvasó és 32 könyv. Minden könyvön belül egy tömb tartalmazza a kölcsönzéseit; a `"visszahozva": null` jelenti, hogy a könyv még kint van.

```json
{
  "olvasok": [
    { "id": 1, "nev": "Kiss Anna", "osztaly": "10.A" }
  ],
  "konyvek": [
    {
      "id": 1,
      "cim": "Egri csillagok",
      "szerzo": "Gárdonyi Géza",
      "mufaj": "történelmi",
      "kiadasEve": 1899,
      "oldalszam": 624,
      "ar": 3990,
      "kolcsonzesek": [
        { "olvasoId": 9, "kiadva": "2026-11-28", "visszahozva": null }
      ]
    }
  ]
}
```

A könyvek ugyanazok, mint a 9. rész `konyvek.txt`-jében (a kölcsönzött állapot is egyezik). A sorozat 11–18. része ezzel az állománnyal dolgozik.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Osztályok a JSON szerkezetéhez: gyökérobjektum, listák, beágyazott lista | `Modell.cs` |
| Számított tulajdonság, amely nem kerül a fájlba: `[JsonIgnore]` | `Konyv.Kolcsonozve` |
| `null` érték: még nincs visszahozva | `Kolcsonzes.Visszahozva` (`DateTime?`) |
| Beállítások: camelCase nevek, tagolt mentés, ékezetek | `MainWindow.Opciok` |
| Beolvasás: `JsonSerializer.Deserialize`, hibakezelés (`JsonException`) | `Betoltes()` |
| Mentés: `JsonSerializer.Serialize`, minden változás után | `Mentes()` |
| Kapcsolat azonosítóval: az olvasó neve az `olvasoId` alapján | `OlvasoNeve()` |
| Módosítás: új kölcsönzés, visszahozás | `btnKolcsonzes_Click`, `btnVisszahozas_Click` |

## Fájlok

- `Konyvtar/konyvtar.json` – az adatok
- `Konyvtar/Modell.cs` – az osztályok (`KonyvtarAdatok`, `Olvaso`, `Konyv`, `Kolcsonzes`)
- `Konyvtar/MainWindow.xaml` – a felület
- `Konyvtar/MainWindow.xaml.cs` – beolvasás, megjelenítés, kölcsönzés, mentés

A többi fájl (`App.xaml`, `AssemblyInfo.cs`) a Visual Studio „WPF Application” sablonjából való, változatlanul.
