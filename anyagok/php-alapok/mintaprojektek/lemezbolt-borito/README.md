# Lemezbolt borítóképekkel – PHP alapok mintaprojekt

A „PHP alapok” sorozat 16. részének (Képfeltöltés) teljes példája: borító feltöltése, cseréje és levétele, a tartalom ellenőrzésével. A feltöltött képek a `boritok` mappába kerülnek.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemezbolt-borito/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| Ellenőrzés a fájl tartalma alapján | `kepHiba`, `kepTipus` |
| Véletlen fájlnév, mentés, törlés | `kepMentes`, `kepTorles` |
| Nem kötelező fájlmező, a csere sorrendje | `szerkesztes.php` |
| Közös rajz, ha nincs kép | `boritoUrl` |
