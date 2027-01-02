# Lemezbolt kosárral – PHP alapok mintaprojekt

A „PHP alapok” sorozat 14. részének (Süti és munkamenet) teljes példája: kosár darabszámokkal, megrendelés, és egyszer megjelenő üzenetek munkamenetben. A rendelések a `rendelesek.json` fájlba kerülnek, ezt a program hozza létre.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-kosar/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Munkamenet indítása egy helyen | a `functions.php` eleje |
| Kosár `id => darab` alakban | `kosarban`, `kosarbaTesz`, `kosarTetelek` |
| Üzenet a következő oldalnak | `uzen`, `uzenet` |
| Megrendelés az akkori árral | `rendeles.php` |
