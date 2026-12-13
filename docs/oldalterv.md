# A weboldal terve

Állapot: **az oldal él** a GitHub Pages-en: https://sandorlaszlo.github.io/oktatoanyagok/ (ideiglenesen; a végleges tárhely később dől el).

## Cél

Egy helyen, igényes felületen érjék el a diákok az összes elméleti jegyzetet és a hozzájuk tartozó mintaprojekteket.
Új anyagnál elég a repóba feltölteni a mappát: az oldal magától frissül.

## Oldalak

```
Kezdőlap  /
 ├─ Bemutatkozó sáv: mi ez az oldal, kinek szól
 ├─ Legutóbb frissített anyagok (a git-előzményből, 5–6 db)
 └─ Kurzusok kártyákon (cím, leírás, technológiák, részek száma)

Kurzus oldal  /<kurzus>/
 ├─ Leírás, technológiák
 ├─ Részek listája sorszám szerint (cím, utolsó frissítés, mintaprojekt jelvény)
 └─ Mintaprojektek: mit tartalmaz, melyik részekhez tartozik, link a GitHub-mappára

Jegyzet oldal  /<kurzus>/<resz>/
 ├─ Vékony felső sáv: kezdőlap › kurzus › rész, előző / következő rész
 ├─ A jegyzet változatlanul (a saját stílusával)
 └─ Lent: „A rész mintaprojektje” doboz, link a forrásra

Keresés  (fejlécben, minden oldalon)
 └─ Teljes szöveges keresés az összes jegyzetben
```

## Működés

- **Adatforrás:** a `kurzus.yml` és `info.yml` fájlok. Ebből készül a navigáció, a listák és a „következő rész” linkek.
  Kézzel karbantartott tartalomjegyzék nincs.
- **Jegyzetek:** a meglévő HTML-oldalak nem változnak. Build közben kapnak egy felső navigációs sávot és egy alsó dobozt.
- **Mintaprojektek:** nem futnak az oldalon. Az oldal a GitHub-mappájukra linkel, és megmutatja a README-jüket.
- **Keresés:** Pagefind. Build után indexeli az oldalt, szerver nem kell hozzá.

## Technika

| Rész | Választás | Miért |
|---|---|---|
| Oldalgenerátor | Astro | Statikus HTML-t készít, bárhová kitehető; a meglévő HTML-ek gond nélkül beilleszthetők |
| Stílus | Saját CSS a jegyzetek színeivel és betűivel | Egységes a megjelenés a jegyzetekkel, nincs külön függőség |
| Keresés | Pagefind | Statikus, magyar szövegen is működik |
| Közzététel | GitHub Actions | Minden push után build és feltöltés |

## Megjelenés

- Világos és sötét mód, a rendszer beállítását követi.
- Mobilon is olvasható (a diákok gyakran telefonon nézik).
- Kurzusonként egy kiemelő szín (a `kurzus.yml` `szin` mezője), ezt használják a kártyák és a jelvények.
- Nyomtatható jegyzet oldal (navigációs sáv nélkül).

## Nyitott kérdések

- **Tárhely:** Cloudflare Pages, GitHub Pages vagy iskolai szerver. A felépítés mindhárommal működik, csak a feltöltési lépés más.
- **Saját domain:** kell-e, és milyen néven.
- **Diasorok:** később is kerüljenek-e fel (PDF-ként), vagy maradjon csak a HTML.
