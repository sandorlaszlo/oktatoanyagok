# Lemezbolt szerkeszthető készlet, adatbázissal – PHP alapok mintaprojekt

A „PHP alapok” sorozat 19. részének (CRUD adatbázissal) teljes példája: felvétel, szerkesztés és törlés MySQL-ben, ugyanazokkal az oldalakkal, mint a 13. rész JSON-os mintájában. A program módosítja a `lemezek` táblát: ha vissza akarod állítani, importáld újra a `lemezbolt.sql` fájlt (előbb töröld az adatbázist).

## Indítás

Előbb az adatbázis kell: indítsd el a XAMPP-ban a **MySQL**-t és az **Apache**-ot, nyisd meg a `http://localhost/phpmyadmin` címet, és az **Importálás** fülön töltsd be a `lemezbolt.sql` fájlt. A belépési adatok a `config.php`-ban vannak (XAMPP alapbeállítás: `root`, jelszó nélkül). Ha átírod a sajátodra, a `config.php`-t ne töltsd fel GitHubra. Külön telepített PHP-nál a `php.ini`-ben kell az `extension=mysqli` sor.

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-crud/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| `INSERT`, `UPDATE`, `DELETE` paraméterekkel | `LemezTar.php`: `uj`, `modosit`, `torol` |
| Új azonosító és a törölt sorok száma | `insert_id`, `affected_rows` |
| Ellenőrzés, a duplikátum kiszűrése | `ellenoriz` a `functions.php`-ban, `van` a tárban |
| Közös űrlap, üzenet a következő oldalnak | `urlap.php`, `uzen`, `uzenet` |
