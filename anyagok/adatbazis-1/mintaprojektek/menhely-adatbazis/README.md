# Menhely adatbázis

Egy kitalált kisállat-menhely adatbázisa: az Adatbázis I. 18. részének kidolgozott mintaprojektje.

| Tábla | Egy rekord jelentése | Rekordok |
|---|---|---|
| `fajok` | egy állatfaj | 4 |
| `allatok` | egy menhelyre került állat | 16 |
| `orokbefogadok` | egy örökbefogadó | 7 |
| `orokbefogadasok` | melyik állatot ki és mikor fogadta örökbe, visszahozta-e | 9 |
| `kezelestipusok` | egy kezelésfajta a mai árával | 6 |
| `kezelesek` | melyik állat mikor milyen kezelést kapott, mennyiért | 31 |

## Betöltés

- **phpMyAdmin:** a kezdőlapon Importálás fül, a `menhely.sql` kiválasztása, majd az Importálás gomb.
- **Parancssor:**

  ```
  mysql -u root -p --default-character-set=utf8mb4 < menhely.sql
  ```

A script újra lefuttatható: a táblákat törli, és az eredeti adatokkal hozza létre.
