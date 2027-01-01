# Lemezbolt katalógus – PHP alapok mintaprojekt

A „PHP alapok” sorozat 6. részének (Adatlista táblázatban és kártyákon) teljes példája: a lemezek kártyákon, borítóképpel, alattuk árlista.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/katalogus/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Biztonságos kiírás (`e`, `htmlspecialchars`) | `functions.php`, és minden `<?= e(…) ?>` |
| Sablonrész ciklusban (`require`) | `kartya.php` |
| HTML-t adó függvény belső védelemmel | `jelveny` |
| Hiányzó borító, üres lista | `??` a `kartya.php`-ban, `if` az `index.php`-ban |
