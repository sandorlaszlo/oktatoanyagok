# Lemezbolt kereső űrlappal – PHP alapok mintaprojekt

A „PHP alapok” sorozat 10. részének (Kereső és szűrő űrlappal) teljes példája: keresés, szűrés, rendezés és lapozás, minden beállítás a címsorban.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-urlappal/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Beérkező értékek biztonságos kiolvasása | `szoveg`, `egesz` a `functions.php`-ban |
| Az űrlap emlékszik (`value`, `selected`, `checked`) | az `index.php` űrlapja |
| Link, amely megtartja a többi szűrőt (`http_build_query`) | `lapcim` |
| Lapozás (`array_slice`, `ceil`) | az `index.php` teteje és alja |
