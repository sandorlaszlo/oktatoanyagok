# Lemezbolt polc – PHP alapok mintaprojekt

A „PHP alapok” sorozat 5. részének (Függvények és több fájl) teljes példája: ugyanaz a bolt három fájlra bontva: oldal, függvények, adatok.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-polc/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| `require_once`, `require` visszatérési értékkel | `index.php` teteje |
| Típusok, alapértelmezett érték, `?float`, `?array` | `functions.php` |
| HTML-t adó kis függvények | `jelveny`, `keszletJelveny` |
| Adatfájl `return` tömbbel | `adatok.php` |
