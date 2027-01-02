# Lemezbolt osztályokkal – PHP alapok mintaprojekt

A „PHP alapok” sorozat 17. részének (Osztályok PHP-ban) teljes példája: lista, szűrés és részletek oldal, ahol a lemezek objektumok, a tárolásukról pedig egyetlen osztály tud.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-osztalyokkal/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Konstruktorban előléptetett, típusos tulajdonságok, `readonly` | `Lemez.php` |
| Tömbből objektum statikus metódussal | `Lemez::tombbol` |
| Gyűjtemény osztály | `LemezTar.php` |
| Oldalak, amelyek nem tudnak a JSON-ról | `index.php`, `reszletek.php` |
