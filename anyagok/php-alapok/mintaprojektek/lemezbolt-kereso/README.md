# Lemezbolt kereső – PHP alapok mintaprojekt

A „PHP alapok” sorozat 7. részének (Szűrés, rendezés, összesítés) teljes példája: szűrhető, rendezhető lista, a fájl tetején lévő négy beállítással.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-kereso/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| `array_filter`, kikapcsolható feltételek | `szur` |
| `usort`, `match` és `<=>` | `rendez` |
| `array_merge(...)`, `array_count_values` | `mufajSzamok` |
| `array_column`, `array_sum` | átlagár az `index.php`-ban |
