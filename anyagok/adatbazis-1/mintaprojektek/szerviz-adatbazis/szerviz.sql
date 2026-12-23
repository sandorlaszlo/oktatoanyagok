-- Informatikai szerviz – az Adatbázis I. jegyzetek példaadatbázisa (kitalált adatok)
-- Importálás: phpMyAdmin → Importálás fül, vagy parancssorból:
--   mysql -u root --default-character-set=utf8mb4 < szerviz.sql
-- Figyelem: ha már van ilyen nevű adatbázis, a fájl törli és újra létrehozza.

SET NAMES utf8mb4;
DROP DATABASE IF EXISTS szerviz;
CREATE DATABASE szerviz CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE szerviz;

CREATE TABLE ugyfelek (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nev VARCHAR(80) NOT NULL,
  tipus VARCHAR(20) NOT NULL,          -- magánszemély, cég, intézmény
  varos VARCHAR(50) NOT NULL,
  email VARCHAR(100),
  telefon VARCHAR(20),
  regisztralt DATE NOT NULL
);

CREATE TABLE technikusok (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nev VARCHAR(80) NOT NULL,
  szakterulet VARCHAR(30) NOT NULL,
  oradij INT NOT NULL,                 -- Ft/óra
  belepett DATE NOT NULL
);

CREATE TABLE eszkozok (
  id INT AUTO_INCREMENT PRIMARY KEY,
  ugyfel_id INT NOT NULL,
  tipus VARCHAR(20) NOT NULL,          -- laptop, asztali gép, nyomtató, router, monitor, telefon
  gyarto VARCHAR(40),
  modell VARCHAR(60) NOT NULL,
  vasarolva DATE,
  FOREIGN KEY (ugyfel_id) REFERENCES ugyfelek(id)
);

CREATE TABLE hibajegyek (
  id INT AUTO_INCREMENT PRIMARY KEY,
  eszkoz_id INT NOT NULL,
  technikus_id INT,                    -- NULL: még nincs kiosztva
  hiba VARCHAR(100) NOT NULL,
  prioritas INT NOT NULL,              -- 1: alacsony, 2: közepes, 3: magas
  allapot VARCHAR(20) NOT NULL,        -- új, folyamatban, kész, elutasítva
  bejelentve DATETIME NOT NULL,
  lezarva DATE,                        -- NULL: még nincs lezárva
  munkaora DECIMAL(4,1),
  FOREIGN KEY (eszkoz_id) REFERENCES eszkozok(id),
  FOREIGN KEY (technikus_id) REFERENCES technikusok(id)
);

CREATE TABLE alkatreszek (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nev VARCHAR(80) NOT NULL,
  kategoria VARCHAR(30) NOT NULL,
  gyarto VARCHAR(40) NOT NULL,
  ar INT NOT NULL,                     -- nettó ár, Ft
  keszlet INT NOT NULL,                -- raktáron lévő darabszám
  garancia_honap INT                   -- NULL: nincs garancia
);

CREATE TABLE felhasznalt_alkatreszek (
  hibajegy_id INT NOT NULL,
  alkatresz_id INT NOT NULL,
  mennyiseg INT NOT NULL,
  PRIMARY KEY (hibajegy_id, alkatresz_id),
  FOREIGN KEY (hibajegy_id) REFERENCES hibajegyek(id),
  FOREIGN KEY (alkatresz_id) REFERENCES alkatreszek(id)
);

INSERT INTO ugyfelek (id, nev, tipus, varos, email, telefon, regisztralt) VALUES
  (1, 'Kovács Júlia', 'magánszemély', 'Győr', 'kovacs.julia@example.com', '+36 30 555 0101', '2024-02-12'),
  (2, 'Rába Könyvelőiroda Kft.', 'cég', 'Győr', 'iroda@rabakonyvelo.example', '+36 96 555 100', '2023-05-03'),
  (3, 'Őri Balázs', 'magánszemély', 'Mosonmagyaróvár', 'ori.balazs@example.com', '+36 70 555 0102', '2025-01-20'),
  (4, 'Szent Márton Általános Iskola', 'intézmény', 'Pannonhalma', 'titkarsag@szentmarton.example', '+36 96 555 210', '2022-09-01'),
  (5, 'Nagy Tamás', 'magánszemély', 'Csorna', NULL, '+36 20 555 0103', '2025-03-14'),
  (6, 'Lajta Fogászat Bt.', 'cég', 'Mosonmagyaróvár', 'recepcio@lajtafog.example', '+36 96 555 320', '2023-11-28'),
  (7, 'Ács Dóra', 'magánszemély', 'Győr', 'acs.dora@example.com', '+36 30 555 0104', '2024-10-07'),
  (8, 'Kisalföld Pékség Kft.', 'cég', 'Csorna', 'info@kisalfoldpek.example', NULL, '2024-04-22'),
  (9, 'Szabó Levente', 'magánszemély', 'Győr', 'szabo.levente@example.com', '+36 70 555 0105', '2025-06-30'),
  (10, 'Városi Könyvtár', 'intézmény', 'Kapuvár', 'konyvtar@kapuvar.example', '+36 96 555 430', '2022-10-11'),
  (11, 'Ökrös Petra', 'magánszemély', 'Sopron', 'okros.petra@example.com', '+36 20 555 0106', '2025-09-08'),
  (12, 'Tóth Gábor', 'magánszemély', 'Győr', NULL, '+36 30 555 0107', '2023-08-17'),
  (13, 'Pannon Autószerviz Kft.', 'cég', 'Győr', 'muhely@pannonauto.example', '+36 96 555 540', '2023-01-25'),
  (14, 'Éles Márton', 'magánszemély', 'Tata', 'eles.marton@example.com', NULL, '2026-01-15'),
  (15, 'Horváth Anna', 'magánszemély', 'Kapuvár', 'horvath.anna@example.com', '+36 70 555 0108', '2024-12-02'),
  (16, 'Duna Utazási Iroda Kft.', 'cég', 'Komárom', 'hello@dunautazas.example', '+36 34 555 650', '2025-02-18'),
  (17, 'Varga Zsófia', 'magánszemély', 'Győr', 'varga.zsofia@example.com', '+36 20 555 0109', '2026-02-03'),
  (18, 'Napsugár Óvoda', 'intézmény', 'Győr', 'ovoda@napsugar.example', '+36 96 555 760', '2023-09-14'),
  (19, 'Molnár Péter', 'magánszemély', 'Sopron', 'molnar.peter@example.com', '+36 30 555 0110', '2024-06-19'),
  (20, 'Fertő Panzió Bt.', 'cég', 'Sopron', 'foglalas@fertopanzio.example', '+36 99 555 870', '2024-08-05'),
  (21, 'Kiss Eszter', 'magánszemély', 'Győr', NULL, NULL, '2026-03-27'),
  (22, 'Németh Ádám', 'magánszemély', 'Csorna', 'nemeth.adam@example.com', '+36 70 555 0111', '2025-11-11'),
  (23, 'Úrházi Lilla', 'magánszemély', 'Mosonmagyaróvár', 'urhazi.lilla@example.com', '+36 20 555 0112', '2026-04-09'),
  (24, 'Bakony Bútor Kft.', 'cég', 'Pannonhalma', 'rendeles@bakonybutor.example', '+36 96 555 980', '2026-05-21');

INSERT INTO technikusok (id, nev, szakterulet, oradij, belepett) VALUES
  (1, 'Farkas Bence', 'laptop', 9500, '2019-03-01'),
  (2, 'Balogh Nóra', 'hálózat', 11000, '2017-09-15'),
  (3, 'Simon Dániel', 'asztali gép', 8500, '2021-06-01'),
  (4, 'Lukács Réka', 'nyomtató', 8000, '2022-02-14'),
  (5, 'Fekete Zoltán', 'adatmentés', 12500, '2015-11-02'),
  (6, 'Papp Olivér', 'laptop', 7000, '2026-09-01');

INSERT INTO eszkozok (id, ugyfel_id, tipus, gyarto, modell, vasarolva) VALUES
  (1, 1, 'laptop', 'Lenovo', 'IdeaPad 3', '2023-09-10'),
  (2, 1, 'telefon', 'Samsung', 'Galaxy A54', '2024-05-02'),
  (3, 2, 'asztali gép', 'Dell', 'OptiPlex 3090', '2022-03-18'),
  (4, 2, 'asztali gép', 'Dell', 'OptiPlex 3090', '2022-03-18'),
  (5, 2, 'nyomtató', 'HP', 'LaserJet Pro M404', '2021-11-05'),
  (6, 3, 'laptop', 'Asus', 'VivoBook 15', '2024-08-21'),
  (7, 4, 'asztali gép', 'HP', 'ProDesk 400', '2021-08-25'),
  (8, 4, 'asztali gép', 'HP', 'ProDesk 400', '2021-08-25'),
  (9, 4, 'laptop', 'Lenovo', 'ThinkPad E15', '2023-01-30'),
  (10, 4, 'router', 'MikroTik', 'hAP ac2', '2022-06-14'),
  (11, 5, 'asztali gép', NULL, 'egyedi összeállítás', NULL),
  (12, 6, 'laptop', 'HP', 'ProBook 450', '2024-02-09'),
  (13, 6, 'nyomtató', 'Brother', 'HL-L2350DW', '2023-04-27'),
  (14, 7, 'laptop', 'Dell', 'Inspiron 15', '2025-01-08'),
  (15, 8, 'asztali gép', 'Dell', 'Vostro 3710', '2023-07-12'),
  (16, 8, 'router', 'TP-Link', 'Archer AX55', '2024-03-03'),
  (17, 9, 'laptop', 'Lenovo', 'Legion 5', '2025-05-16'),
  (18, 9, 'monitor', 'LG', '27GP850', '2025-05-16'),
  (19, 10, 'asztali gép', 'HP', 'ProDesk 400', '2020-10-20'),
  (20, 10, 'nyomtató', 'Brother', 'DCP-L2540DN', '2020-10-20'),
  (21, 11, 'laptop', 'Acer', 'Aspire 5', '2023-12-19'),
  (22, 12, 'asztali gép', NULL, 'egyedi összeállítás', '2019-06-11'),
  (23, 12, 'monitor', 'Samsung', 'S24F350', '2019-06-11'),
  (24, 13, 'laptop', 'Dell', 'Latitude 5530', '2023-02-22'),
  (25, 13, 'router', 'MikroTik', 'RB4011', '2023-02-22'),
  (26, 13, 'nyomtató', 'HP', 'LaserJet M209', '2024-09-30'),
  (27, 14, 'laptop', 'Asus', 'ZenBook 14', '2025-11-28'),
  (28, 15, 'laptop', 'HP', 'Pavilion 15', NULL),
  (29, 16, 'asztali gép', 'Lenovo', 'ThinkCentre M70', '2024-01-15'),
  (30, 16, 'nyomtató', 'Brother', 'HL-L2350DW', '2024-01-15'),
  (31, 17, 'laptop', 'Lenovo', 'IdeaPad 5', '2024-09-05'),
  (32, 18, 'laptop', 'Acer', 'TravelMate P2', '2022-09-19'),
  (33, 18, 'nyomtató', 'HP', 'LaserJet Pro M404', '2022-09-19'),
  (34, 19, 'asztali gép', NULL, 'egyedi összeállítás', '2022-12-03'),
  (35, 20, 'router', 'Ubiquiti', 'Dream Machine', '2024-08-05'),
  (36, 20, 'laptop', 'Dell', 'Inspiron 15', '2024-08-06'),
  (37, 22, 'laptop', 'Lenovo', 'ThinkPad T14', '2025-10-10'),
  (38, 22, 'telefon', 'Xiaomi', 'Redmi Note 12', '2023-10-01');

INSERT INTO hibajegyek (id, eszkoz_id, technikus_id, hiba, prioritas, allapot, bejelentve, lezarva, munkaora) VALUES
  (1, 2, 2, 'Törött a kijelző', 2, 'kész', '2025-09-09 13:35:00', '2025-09-18', 0.5),
  (2, 15, 5, 'Elvesztek a fájlok', 3, 'kész', '2025-09-15 15:30:00', '2025-09-18', 5.0),
  (3, 29, 1, 'Rossz a rendszeróra, elállítódik', 3, 'kész', '2025-10-17 11:10:00', '2025-10-20', 1.5),
  (4, 8, 1, 'Nem kapcsol be', 2, 'kész', '2025-10-20 15:50:00', '2025-10-23', 2.0),
  (5, 24, 1, 'Nem indul el a Windows', 2, 'kész', '2025-10-23 15:30:00', '2025-10-27', 1.5),
  (6, 35, 2, 'Időnként megszakad az internet', 3, 'kész', '2025-10-28 11:20:00', '2025-11-06', 2.5),
  (7, 10, 2, 'Gyenge a Wi-Fi jel', 3, 'kész', '2025-10-30 15:55:00', '2025-11-10', 1.5),
  (8, 17, 1, 'Nem töltődik az akkumulátor', 2, 'kész', '2025-11-03 12:35:00', '2025-11-10', 1.0),
  (9, 20, 4, 'Begyűri a papírt', 2, 'kész', '2025-11-07 11:15:00', '2025-11-10', 0.5),
  (10, 20, 4, 'Elkenődik a nyomat', 2, 'kész', '2025-11-19 10:40:00', '2025-11-24', 1.0),
  (11, 28, 1, 'Nem működik néhány billentyű', 2, 'kész', '2025-12-24 12:40:00', '2025-12-26', 1.5),
  (12, 3, 5, 'Elvesztek a fájlok', 2, 'kész', '2025-12-31 13:50:00', '2025-12-31', 4.0),
  (13, 16, 2, 'Gyenge a Wi-Fi jel', 3, 'kész', '2026-01-08 15:35:00', '2026-01-09', 2.5),
  (14, 16, 2, 'Gyenge a Wi-Fi jel', 2, 'elutasítva', '2026-01-14 09:40:00', '2026-01-15', 0.5),
  (15, 24, 1, 'Repedt a kijelző', 3, 'kész', '2026-02-02 08:50:00', '2026-02-11', 1.5),
  (16, 28, 1, 'Nem működik néhány billentyű', 2, 'kész', '2026-02-04 10:10:00', '2026-02-10', 1.0),
  (17, 13, 4, 'Halványan nyomtat', 2, 'kész', '2026-02-13 13:10:00', '2026-02-19', 0.5),
  (18, 16, 2, 'Elfelejtett admin jelszó', 3, 'kész', '2026-02-16 16:20:00', '2026-02-18', 0.5),
  (19, 36, 1, 'Túlmelegszik, magától kikapcsol', 3, 'kész', '2026-02-18 13:30:00', '2026-02-18', 1.5),
  (20, 20, 4, 'Halványan nyomtat', 3, 'kész', '2026-03-02 09:45:00', '2026-03-05', 1.5),
  (21, 36, 1, 'Repedt a kijelző', 1, 'kész', '2026-03-05 09:50:00', '2026-03-06', 1.0),
  (22, 3, 3, 'Zajos a hűtés', 2, 'kész', '2026-03-09 10:20:00', '2026-03-16', 0.5),
  (23, 10, 2, 'Gyenge a Wi-Fi jel', 3, 'kész', '2026-03-19 16:45:00', '2026-03-23', 2.0),
  (24, 10, 2, 'Gyenge a Wi-Fi jel', 3, 'kész', '2026-03-30 15:30:00', '2026-04-03', 2.5),
  (25, 36, 1, 'Lassú, állandóan tölt', 3, 'kész', '2026-04-13 08:55:00', '2026-04-16', 1.0),
  (26, 14, 1, 'Nem működik néhány billentyű', 3, 'kész', '2026-04-21 08:40:00', '2026-04-21', 0.5),
  (27, 11, 3, 'Nem indul el a Windows', 2, 'kész', '2026-04-27 12:00:00', '2026-05-01', 2.5),
  (28, 24, 3, 'Folyadék került a gépbe', 3, 'kész', '2026-04-30 10:10:00', '2026-05-04', 3.0),
  (29, 17, 1, 'Lassú, állandóan tölt', 3, 'kész', '2026-05-18 13:10:00', '2026-05-19', 2.0),
  (30, 11, 3, 'Rossz a rendszeróra, elállítódik', 2, 'kész', '2026-05-25 13:00:00', '2026-05-27', 1.0),
  (31, 32, 1, 'Nem indul el a Windows', 3, 'kész', '2026-05-28 14:55:00', '2026-06-01', 2.0),
  (32, 12, 1, 'Túlmelegszik, magától kikapcsol', 3, 'kész', '2026-06-10 15:40:00', '2026-06-12', 1.5),
  (33, 1, 1, 'Lassú, állandóan tölt', 2, 'elutasítva', '2026-06-15 16:55:00', '2026-06-16', 0.5),
  (34, 23, 3, 'Villog a kép', 2, 'kész', '2026-06-19 12:25:00', '2026-06-22', 0.5),
  (35, 1, 3, 'Repedt a kijelző', 1, 'kész', '2026-06-22 12:45:00', '2026-06-29', 2.5),
  (36, 19, 3, 'Nem indul el a Windows', 2, 'kész', '2026-06-29 10:40:00', '2026-07-06', 2.0),
  (37, 28, 1, 'Repedt a kijelző', 2, 'kész', '2026-06-30 12:20:00', '2026-07-01', 2.0),
  (38, 24, 1, 'Túlmelegszik, magától kikapcsol', 2, 'kész', '2026-07-06 13:40:00', '2026-07-07', 1.5),
  (39, 24, 1, 'Nem indul el a Windows', 1, 'kész', '2026-07-13 08:25:00', '2026-07-15', 3.0),
  (40, 4, 5, 'Elvesztek a fájlok', 2, 'kész', '2026-07-20 09:30:00', '2026-07-23', 4.0),
  (41, 30, 4, 'Elkenődik a nyomat', 1, 'kész', '2026-07-23 13:05:00', '2026-08-03', 1.5),
  (42, 20, 4, 'Nem látszik a hálózaton', 2, 'kész', '2026-07-31 15:30:00', '2026-08-10', 1.0),
  (43, 34, 5, 'Elvesztek a fájlok', 3, 'kész', '2026-08-04 13:30:00', '2026-08-10', 4.5),
  (44, 10, 2, 'Gyenge a Wi-Fi jel', 3, 'kész', '2026-08-05 13:20:00', '2026-08-10', 1.5),
  (45, 27, 3, 'Lassú, állandóan tölt', 2, 'kész', '2026-08-21 12:45:00', '2026-08-27', 0.5),
  (46, 10, 2, 'Elfelejtett admin jelszó', 3, 'kész', '2026-08-24 15:50:00', '2026-08-31', 0.5),
  (47, 24, 1, 'Nem töltődik az akkumulátor', 2, 'kész', '2026-09-03 14:55:00', '2026-09-07', 1.0),
  (48, 29, 5, 'Elvesztek a fájlok', 1, 'kész', '2026-09-09 15:25:00', '2026-09-11', 4.0),
  (49, 27, 1, 'Folyadék került a gépbe', 1, 'kész', '2026-09-14 15:40:00', '2026-09-15', 4.0),
  (50, 5, 4, 'Halványan nyomtat', 3, 'kész', '2026-09-17 15:15:00', '2026-09-21', 0.5),
  (51, 3, 3, 'Rossz a rendszeróra, elállítódik', 3, 'folyamatban', '2026-09-24 16:15:00', NULL, NULL),
  (52, 24, 3, 'Lassú, állandóan tölt', 2, 'folyamatban', '2026-09-28 13:25:00', NULL, NULL),
  (53, 8, 3, 'Zajos a hűtés', 3, 'folyamatban', '2026-10-06 12:00:00', NULL, NULL),
  (54, 2, 2, 'Törött a kijelző', 1, 'folyamatban', '2026-10-08 12:35:00', NULL, NULL),
  (55, 19, 3, 'Nem indul el a Windows', 2, 'folyamatban', '2026-10-12 14:20:00', NULL, NULL),
  (56, 29, 5, 'Elvesztek a fájlok', 3, 'folyamatban', '2026-10-14 09:55:00', NULL, NULL),
  (57, 24, NULL, 'Nem indul el a Windows', 3, 'új', '2026-10-26 16:20:00', NULL, NULL),
  (58, 31, NULL, 'Nem működik néhány billentyű', 2, 'új', '2026-10-30 13:35:00', NULL, NULL),
  (59, 12, NULL, 'Nem töltődik az akkumulátor', 3, 'új', '2026-11-02 16:10:00', NULL, NULL),
  (60, 23, NULL, 'Villog a kép', 1, 'új', '2026-11-13 08:35:00', NULL, NULL);

INSERT INTO alkatreszek (id, nev, kategoria, gyarto, ar, keszlet, garancia_honap) VALUES
  (1, '8 GB DDR4 memória', 'memória', 'Kingston', 9990, 24, 60),
  (2, '16 GB DDR4 memória', 'memória', 'Kingston', 17490, 18, 60),
  (3, '16 GB DDR5 memória', 'memória', 'Corsair', 24990, 9, 60),
  (4, '32 GB DDR5 memória', 'memória', 'Corsair', 44990, 4, 60),
  (5, '8 GB DDR4 SODIMM memória', 'memória', 'Crucial', 10490, 15, 60),
  (6, '16 GB DDR4 SODIMM memória', 'memória', 'Crucial', 18290, 11, 60),
  (7, '250 GB SATA SSD', 'SSD', 'Crucial', 13990, 12, 36),
  (8, '500 GB NVMe SSD', 'SSD', 'Samsung', 21990, 16, 60),
  (9, '1 TB NVMe SSD', 'SSD', 'Samsung', 36990, 10, 60),
  (10, '1 TB SATA SSD', 'SSD', 'Kingston', 29990, 7, 36),
  (11, '2 TB NVMe SSD', 'SSD', 'Samsung', 67990, 2, 60),
  (12, '1 TB merevlemez', 'merevlemez', 'Seagate', 19990, 6, 24),
  (13, '4 TB merevlemez', 'merevlemez', 'Western Digital', 42990, 3, 36),
  (14, '8 TB NAS merevlemez', 'merevlemez', 'Western Digital', 89990, 1, 60),
  (15, '450 W tápegység', 'tápegység', 'Seasonic', 19990, 8, 36),
  (16, '650 W tápegység', 'tápegység', 'Seasonic', 32990, 5, 60),
  (17, '65 W laptoptöltő', 'tápegység', 'Lenovo', 12990, 13, 12),
  (18, '90 W laptoptöltő', 'tápegység', 'HP', 15490, 9, 12),
  (19, 'Laptopakkumulátor 45 Wh', 'akkumulátor', 'Lenovo', 24990, 6, 12),
  (20, 'Laptopakkumulátor 57 Wh', 'akkumulátor', 'Dell', 28990, 4, 12),
  (21, 'CMOS elem CR2032', 'akkumulátor', 'Varta', 390, 80, NULL),
  (22, '14" laptopkijelző', 'kijelző', 'LG', 34990, 3, 12),
  (23, '15,6" laptopkijelző', 'kijelző', 'LG', 36990, 5, 12),
  (24, 'Laptopbillentyűzet, magyar', 'billentyűzet', 'Lenovo', 11990, 7, 12),
  (25, 'USB billentyűzet, magyar', 'billentyűzet', 'Logitech', 6990, 20, 24),
  (26, 'Vezeték nélküli egér', 'egér', 'Logitech', 5490, 26, 24),
  (27, 'USB egér', 'egér', 'Genius', 2490, 35, 12),
  (28, 'Gigabites switch, 8 portos', 'hálózat', 'TP-Link', 8990, 10, 36),
  (29, 'Wi-Fi 6 router', 'hálózat', 'TP-Link', 27990, 6, 36),
  (30, 'Wi-Fi 6 hozzáférési pont', 'hálózat', 'Ubiquiti', 45990, 2, 24),
  (31, 'PCIe hálózati kártya', 'hálózat', 'TP-Link', 5990, 0, 36),
  (32, 'Festékkazetta, fekete', 'nyomtató', 'HP', 28990, 8, NULL),
  (33, 'Festékkazetta, színes készlet', 'nyomtató', 'HP', 84990, 2, NULL),
  (34, 'Papírbehúzó görgő', 'nyomtató', 'Brother', 4990, 14, 6),
  (35, 'Nyomtató fixálóegység', 'nyomtató', 'Brother', 39990, 0, 6),
  (36, 'Processzorhűtő', 'hűtés', 'Arctic', 11990, 9, 72),
  (37, 'Laptopventilátor', 'hűtés', 'Dell', 7990, 5, 12),
  (38, 'Hővezető paszta 4 g', 'hűtés', 'Arctic', 2490, 30, NULL),
  (39, 'UTP patch kábel 2 m', 'kábel', 'Legrand', 990, 60, NULL),
  (40, 'HDMI kábel 2 m', 'kábel', 'Hama', 2990, 22, NULL);

INSERT INTO felhasznalt_alkatreszek (hibajegy_id, alkatresz_id, mennyiseg) VALUES
  (2, 13, 1),
  (3, 21, 1),
  (4, 16, 1),
  (5, 8, 1),
  (6, 28, 1),
  (8, 19, 1),
  (8, 18, 2),
  (9, 34, 1),
  (10, 35, 1),
  (11, 24, 1),
  (12, 13, 1),
  (13, 30, 1),
  (15, 22, 1),
  (15, 26, 1),
  (16, 24, 1),
  (17, 32, 1),
  (19, 38, 1),
  (20, 32, 1),
  (20, 39, 1),
  (21, 23, 1),
  (22, 36, 1),
  (22, 38, 1),
  (23, 29, 1),
  (24, 30, 1),
  (25, 5, 1),
  (26, 24, 1),
  (26, 38, 2),
  (27, 8, 1),
  (28, 24, 1),
  (29, 8, 1),
  (30, 21, 1),
  (32, 37, 1),
  (36, 8, 1),
  (36, 25, 2),
  (37, 22, 1),
  (38, 37, 1),
  (38, 38, 2),
  (39, 7, 1),
  (39, 18, 1),
  (40, 13, 1),
  (40, 25, 1),
  (41, 35, 1),
  (41, 39, 2),
  (43, 13, 1),
  (44, 30, 1),
  (44, 39, 2),
  (45, 6, 1),
  (47, 18, 1),
  (48, 13, 1),
  (49, 24, 1),
  (50, 32, 1),
  (50, 39, 1);
