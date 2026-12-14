-- ============================================================
-- Könyvtár – minta adatbázis a "C# és MySQL" jegyzethez
-- MySQL / MariaDB (XAMPP)
-- Importálás: phpMyAdmin → Importálás, vagy
--             mysql -u root < konyvtar.sql
-- ============================================================

SET NAMES utf8mb4;

-- Saját gépen (XAMPP) a szkript az adatbázist is létrehozza.
-- Ha az iskolai szerveren már kaptunk egy adatbázist (és újat nem hozhatunk létre),
-- az alábbi négy sort kommentezzük ki (--), és phpMyAdminban a saját adatbázisunkat
-- kiválasztva importáljunk. Ilyenkor a kapcsolati sztringben is a kapott nevet kell megadni.
DROP DATABASE IF EXISTS konyvtar;
CREATE DATABASE konyvtar
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_hungarian_ci;
USE konyvtar;

-- ------------------------------------------------------------
-- 1. tábla: műfajok (az "egy" oldal)
-- ------------------------------------------------------------
CREATE TABLE mufajok (
    Id  INT         NOT NULL AUTO_INCREMENT,
    Nev VARCHAR(50) NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE (Nev)
) ENGINE = InnoDB;

-- ------------------------------------------------------------
-- 2. tábla: könyvek (a "több" oldal)
-- MufajId: idegen kulcs, NULL is lehet (még nincs besorolva)
-- ------------------------------------------------------------
CREATE TABLE konyvek (
    Id          INT           NOT NULL AUTO_INCREMENT,
    Cim         VARCHAR(100)  NOT NULL,
    Szerzo      VARCHAR(100)  NOT NULL,
    KiadasEve   INT           NOT NULL,
    Ar          DECIMAL(10,2) NOT NULL,
    Kolcsonozve BOOLEAN       NOT NULL DEFAULT FALSE,
    Megjegyzes  VARCHAR(255)  NULL,
    MufajId     INT           NULL,
    PRIMARY KEY (Id),
    CONSTRAINT fk_konyvek_mufaj FOREIGN KEY (MufajId) REFERENCES mufajok (Id),
    CONSTRAINT chk_ar CHECK (Ar >= 0),
    CONSTRAINT chk_kiadas CHECK (KiadasEve BETWEEN 1450 AND 2100)
) ENGINE = InnoDB;

INSERT INTO mufajok (Id, Nev) VALUES
(1, 'Regény'),
(2, 'Ifjúsági'),
(3, 'Fantasy'),
(4, 'Krimi'),
(5, 'Verses epika'),
(6, 'Ismeretterjesztő');

INSERT INTO konyvek (Id, Cim, Szerzo, KiadasEve, Ar, Kolcsonozve, Megjegyzes, MufajId) VALUES
(1,  'Egri csillagok', 'Gárdonyi Géza', 1899, 3490.00, TRUE,  'Kötelező olvasmány', 1),
(2,  'A Pál utcai fiúk', 'Molnár Ferenc', 1906, 2990.00, FALSE, 'Kötelező olvasmány', 2),
(3,  'Abigél', 'Szabó Magda', 1970, 3990.00, TRUE,  NULL, 2),
(4,  'Tüskevár', 'Fekete István', 1957, 3290.00, FALSE, NULL, 2),
(5,  'A kőszívű ember fiai', 'Jókai Mór', 1869, 4290.00, FALSE, 'Két kötetben', 1),
(6,  'Az arany ember', 'Jókai Mór', 1872, 3890.00, FALSE, NULL, 1),
(7,  'Légy jó mindhalálig', 'Móricz Zsigmond', 1920, 2790.00, TRUE,  NULL, 1),
(8,  'A hobbit', 'J. R. R. Tolkien', 1937, 4490.00, FALSE, 'Illusztrált kiadás', 3),
(9,  'Harry Potter és a bölcsek köve', 'J. K. Rowling', 1997, 4990.00, TRUE,  NULL, 3),
(10, 'Gyilkosság az Orient expresszen', 'Agatha Christie', 1934, 3590.00, FALSE, NULL, 4),
(11, 'Toldi', 'Arany János', 1846, 1990.00, FALSE, 'Kötelező olvasmány', 5),
(12, 'A kis herceg', 'Antoine de Saint-Exupéry', 1943, 2490.00, FALSE, 'Még nincs besorolva', NULL);
