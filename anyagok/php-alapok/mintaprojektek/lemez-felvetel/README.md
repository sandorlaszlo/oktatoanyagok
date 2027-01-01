# Új lemez felvétele – PHP alapok mintaprojekt

A „PHP alapok” sorozat 12. részének (POST és ellenőrzés) teljes példája: POST-os űrlap mezőnkénti hibaüzenetekkel és átirányítással. A mentés a 13. rész anyaga.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemez-felvetel/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Űrlap megmutatása és feldolgozása egy oldalon | `uj.php` |
| Ellenőrzés, `$hibak` tömb | `ellenoriz`, `vanMar` |
| Hibaüzenet a mezőnél (`is-invalid`) | `hibaOsztaly`, `hibaUzenet` |
| Post–Redirect–Get | az `uj.php` POST-ága |
