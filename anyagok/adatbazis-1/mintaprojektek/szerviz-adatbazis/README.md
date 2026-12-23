# Szerviz adatbázis

Egy informatikai szerviz kitalált adatai: az Adatbázis I. jegyzetek közös példaadatbázisa.

| Tábla | Egy rekord jelentése | Rekordok |
|---|---|---|
| `ugyfelek` | egy ügyfél (magánszemély, cég, intézmény) | 24 |
| `eszkozok` | egy ügyfél egy eszköze | 38 |
| `hibajegyek` | egy bejelentett hiba | 60 |
| `technikusok` | a szerviz egy dolgozója | 6 |
| `alkatreszek` | egy alkatrész árral és készlettel | 40 |
| `felhasznalt_alkatreszek` | melyik hibajegyhez melyik alkatrészből mennyi kellett | 52 |

## Betöltés

- **phpMyAdmin:** a kezdőlapon Importálás fül, a `szerviz.sql` kiválasztása, majd az Importálás gomb.
- **Parancssor:**

  ```
  mysql -u root -p --default-character-set=utf8mb4 < szerviz.sql
  ```

A fájl törli a meglévő `szerviz` adatbázist, és újra létrehozza az eredeti adatokkal, ezért bármikor visszaállítható vele a kiinduló állapot.
