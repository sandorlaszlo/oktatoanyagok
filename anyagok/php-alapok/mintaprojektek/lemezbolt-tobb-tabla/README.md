# Lemezbolt több táblával – PHP alapok mintaprojekt

A „PHP alapok” sorozat 20. részének (Több tábla, belépés adatbázisból) teljes példája: előadók, műfajok, felhasználók és kívánságlista hat táblában (`lemezbolt_v2.sql`), belépéssel. Próbafiókok: `anna@lemezbolt.hu` / `kekora2027` (admin), `bela@pelda.hu` / `forgoszel8` (vevő).

## Indítás

Előbb az adatbázis kell: indítsd el a XAMPP-ban a **MySQL**-t és az **Apache**-ot, nyisd meg a `http://localhost/phpmyadmin` címet, és az **Importálás** fülön töltsd be a `lemezbolt_v2.sql` fájlt. A belépési adatok a `config.php`-ban vannak (XAMPP alapbeállítás: `root`, jelszó nélkül). Ha átírod a sajátodra, a `config.php`-t ne töltsd fel GitHubra. Külön telepített PHP-nál a `php.ini`-ben kell az `extension=mysqli` sor.

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-tobb-tabla/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Lista egyetlen lekérdezéssel (`JOIN`, `GROUP_CONCAT`) | `LemezTar.php`, `mind` |
| Lemez és műfajai tranzakcióban | `LemezTar.php`, `ment` |
| Legördülő és jelölőnégyzetek az adatbázisból | `lemez.php` |
| Belépés, regisztráció, foglalt e-mail-cím | `FelhasznaloTar.php`, `belepes.php`, `regisztracio.php` |
| Jogosultság és saját adat | `kellAdmin` a `functions.php`-ban, `kivansag.php` |
