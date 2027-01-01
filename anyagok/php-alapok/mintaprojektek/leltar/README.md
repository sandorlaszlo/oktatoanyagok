# Leltár – PHP alapok mintaprojekt

A „PHP alapok” sorozat 4. részének (Tömbök) teljes példája: a Lemezbolt készlete táblázatban, műfajonkénti számlálással és összesítéssel.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/leltar/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Tömbök tömbje, listával az elemekben | `$lemezek` |
| Számlálás kulcsonként (`??`) | `$mufajok` az összesítésben |
| `arsort`, `implode` | műfajok sorrendje, elfogyott lemezek |
| `foreach` kulccsal | műfajjelvények, sorszámozás |
