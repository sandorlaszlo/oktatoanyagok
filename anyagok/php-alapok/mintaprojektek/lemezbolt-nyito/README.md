# Lemezbolt nyitóoldal – PHP alapok mintaprojekt

A „PHP alapok” sorozat 1. részének (Hogyan készül egy PHP-oldal?) teljes példája: egy lemezbolt nyitóoldala néhány változóval és egy akciós lemezzel.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-nyito/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Adatok és számolás a fájl tetején | az első PHP-blokk |
| Érték kiírása HTML-be (`<?= … ?>`) | a sablonban végig |
| Aktuális év | `date("Y")`, a láblécben |
