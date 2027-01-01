# Koncertnaptár – PHP alapok mintaprojekt

A „PHP alapok” sorozat 8. részének (JSON-fájlok, dátumok, ékezetes szövegek) teljes példája: JSON-ból beolvasott koncertek hónapokra bontva, magyar dátumokkal és a hátralévő napokkal.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/koncertnaptar/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| `json_decode`, `JSON_THROW_ON_ERROR`, `file_exists` | `betolt` |
| Magyar hónap- és napnevek, `date`, `strtotime` | `honap`, `magyarDatum` |
| `DateTime::diff` | `napokSzama` |
| Rendezés a magyar ábécé szerint | `abc` |
