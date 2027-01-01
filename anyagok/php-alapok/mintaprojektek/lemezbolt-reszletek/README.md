# Lemezbolt részletek oldallal – PHP alapok mintaprojekt

A „PHP alapok” sorozat 11. részének (Részletek oldal, közös fejléc, 404) teljes példája: lista és részletek oldal közös fejléccel, hasonló lemezekkel és saját 404-es oldallal.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-reszletek/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Elem keresése azonosító alapján | `keresId` |
| 404-es állapotkód, `exit` | `reszletek.php`, `404.php` |
| Közös fejléc és lábléc, oldalanként más címmel | `fejlec.php`, `lablec.php` |
| Vissza a megszűrt listához | `szurok`, `listaCim`, `reszletekCim` |
