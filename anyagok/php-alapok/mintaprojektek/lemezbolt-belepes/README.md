# Lemezbolt belépéssel – PHP alapok mintaprojekt

A „PHP alapok” sorozat 15. részének (Bejelentkezés) teljes példája: regisztráció, belépés, kilépés, jelszócsere, és egy oldal csak adminnak. Próbafiókok: `anna@lemezbolt.hu` / `kekora2027` (admin), `bela@pelda.hu` / `forgoszel8` (vevő). A `felhasznalok.json` csak a tanulás kedvéért van a webmappában: éles oldalon onnan bárki letölthetné.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-belepes/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Jelszó tárolása és ellenőrzése | `password_hash` a `regisztracio.php`-ban, `password_verify` a `beleptet` függvényben |
| Védett oldal, vissza oda, ahová indult | `kellBelepes`, `belepes.php` |
| Szerepkör, 403 | `admin`, `kellAdmin`, `ar.php` |
| Sütibeállítások, új azonosító belépéskor | a `functions.php` eleje, `session_regenerate_id` |
