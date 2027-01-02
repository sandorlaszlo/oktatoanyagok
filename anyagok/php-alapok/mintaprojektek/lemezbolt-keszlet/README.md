# Lemezbolt szerkeszthető készlet – PHP alapok mintaprojekt

A „PHP alapok” sorozat 13. részének (Mentés, szerkesztés, törlés JSON-ban) teljes példája: felvétel, szerkesztés és törlés, az adatok a `lemezek.json` fájlban. A program átírja ezt a fájlt: próbálgatás előtt készíts róla másolatot.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-keszlet/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Mentés fájlba | `ment` |
| Új azonosító, csere, törlés egy listában | `kovetkezoId`, `cserelId`, `torolId` |
| Közös űrlap a felvételhez és a szerkesztéshez | `urlap.php`, `uj.php`, `szerkesztes.php` |
| Törlés rákérdezéssel, POST-tal | `torles.php` |
