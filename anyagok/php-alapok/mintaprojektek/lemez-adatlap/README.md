# Lemez adatlapja – PHP alapok mintaprojekt

A „PHP alapok” sorozat 2. részének (Változók, típusok, szövegek) teljes példája: nyers adatokból olvasható adatlap készül.

## Indítás

Nyisd meg a mappát VS Code-ban (**File → Open Folder…**), majd az `index.php` kódjában jobb kattintás, **PHP Server: Serve project**. A cím: `http://localhost:3000/index.php`

Terminálból: `php -S localhost:3000`. XAMPP-pal: másold a mappát a `C:\xampp\htdocs` mappába, és nyisd meg a `http://localhost/lemez-adatlap/` címet.

## Mit mutat be?

| Téma | Hol van? |
|---|---|
| `mb_substr`, `explode`, `implode` | monogram, évszám, műfajok, rövid leírás |
| `sprintf`, `intdiv`, `%` | a lemez hossza |
| `number_format`, `const` | bruttó és nettó ár |
| Tartalék érték (`??`) | a készlet kiírása |
