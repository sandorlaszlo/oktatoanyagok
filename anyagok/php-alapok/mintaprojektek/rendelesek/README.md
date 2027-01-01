# Rendelések – PHP alapok mintaprojekt

A „PHP alapok” sorozat 9. részének (Hibakeresés) teljes példája: rendelések listája hibás adatokkal is: a rossz rekordok kimaradnak, a hibák a naplóba és a fejlesztői üzenetbe kerülnek.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/rendelesek/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Kivétel dobása és elkapása | `betolt`, `try`–`catch` az `index.php`-ban |
| Adatok ellenőrzése | `ellenoriz` |
| Naplózás | `error_log`, a szerver ablakában |
| Fejlesztői és éles mód | `FEJLESZTES` állandó |
