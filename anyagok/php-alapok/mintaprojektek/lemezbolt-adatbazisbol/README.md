# Lemezbolt adatbázisból – PHP alapok mintaprojekt

A „PHP alapok” sorozat 18. részének (MySQL: kapcsolat és lekérdezés) teljes példája: ugyanaz a bolt, MySQL-adatbázisból (`lemezbolt.sql`), mysqlivel.

## Indítás

Előbb az adatbázis kell: indítsd el a XAMPP-ban a **MySQL**-t és az **Apache**-ot, nyisd meg a `http://localhost/phpmyadmin` címet, és az **Importálás** fülön töltsd be a `lemezbolt.sql` fájlt. A belépési adatok a `config.php`-ban vannak (XAMPP alapbeállítás: `root`, jelszó nélkül). Ha átírod a sajátodra, a `config.php`-t ne töltsd fel GitHubra. Külön telepített PHP-nál a `php.ini`-ben kell az `extension=mysqli` sor.

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-adatbazisbol/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Kapcsolódás, külön beállítófájl | `db.php`, `config.php` |
| Hibakezelés, ha nem fut a MySQL | `indul.php` |
| Paraméteres lekérdezések, kikapcsolható szűrők | `LemezTar.php`, `szurt` |
| Csoportosítás a MySQL-ben | `mufajok` |
