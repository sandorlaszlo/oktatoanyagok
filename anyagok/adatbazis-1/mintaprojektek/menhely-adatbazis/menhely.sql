-- Négy Tappancs kisállat-menhely – mintaprojekt az Adatbázis I. 18. részéhez
-- Minden név és adat kitalált. Újra lefuttatható.

CREATE DATABASE IF NOT EXISTS menhely
  CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE menhely;

DROP TABLE IF EXISTS kezelesek, orokbefogadasok, allatok, kezelestipusok, orokbefogadok, fajok;

CREATE TABLE fajok (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nev VARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE orokbefogadok (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nev VARCHAR(80) NOT NULL,
  varos VARCHAR(50) NOT NULL,
  telefon VARCHAR(20) NOT NULL,
  email VARCHAR(100) UNIQUE
);

CREATE TABLE kezelestipusok (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nev VARCHAR(40) NOT NULL UNIQUE,
  ar INT NOT NULL CHECK (ar >= 0)
);

CREATE TABLE allatok (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nev VARCHAR(30) NOT NULL,
  faj_id INT NOT NULL,
  nem ENUM('hím', 'nőstény') NOT NULL,
  szuletett DATE,
  bekerult DATE NOT NULL,
  chip CHAR(15) UNIQUE,
  FOREIGN KEY (faj_id) REFERENCES fajok(id),
  CHECK (bekerult >= szuletett)
);

CREATE TABLE orokbefogadasok (
  id INT AUTO_INCREMENT PRIMARY KEY,
  allat_id INT NOT NULL,
  orokbefogado_id INT NOT NULL,
  mikor DATE NOT NULL,
  visszahozta DATE,
  FOREIGN KEY (allat_id) REFERENCES allatok(id),
  FOREIGN KEY (orokbefogado_id) REFERENCES orokbefogadok(id),
  CHECK (visszahozta >= mikor)
);

CREATE TABLE kezelesek (
  id INT AUTO_INCREMENT PRIMARY KEY,
  allat_id INT NOT NULL,
  tipus_id INT NOT NULL,
  mikor DATE NOT NULL,
  ar INT NOT NULL CHECK (ar >= 0),
  FOREIGN KEY (allat_id) REFERENCES allatok(id) ON DELETE CASCADE,
  FOREIGN KEY (tipus_id) REFERENCES kezelestipusok(id)
);

INSERT INTO fajok (nev) VALUES ('kutya'), ('macska'), ('nyúl'), ('papagáj');

INSERT INTO orokbefogadok (nev, varos, telefon, email) VALUES
  ('Bodó Ágnes', 'Győr', '+36 30 555 0301', 'bodo.agnes@example.com'),
  ('Rajki Milán', 'Sopron', '+36 20 555 0302', NULL),
  ('Vida Sára', 'Tata', '+36 70 555 0303', 'vida.sara@example.com'),
  ('Marek Zita', 'Győr', '+36 30 555 0304', 'marek.zita@example.com'),
  ('Ócsai Benedek', 'Komárom', '+36 20 555 0305', NULL),
  ('Zólyomi Bátor', 'Győr', '+36 70 555 0306', 'zolyomi@example.com'),
  ('Úri Tekla', 'Csorna', '+36 30 555 0307', 'uri.tekla@example.com');

INSERT INTO kezelestipusok (nev, ar) VALUES
  ('veszettség elleni oltás', 6500), ('kombinált oltás', 9500), ('chipezés', 7000),
  ('ivartalanítás', 38000), ('féreghajtás', 2500), ('fogkő-eltávolítás', 24000);

INSERT INTO allatok (nev, faj_id, nem, szuletett, bekerult, chip) VALUES
  ('Bodza', 1, 'nőstény', '2021-05-10', '2026-02-03', '900108001000011'),
  ('Rezső', 1, 'hím', '2018-09-01', '2026-02-20', '900108001000012'),
  ('Cirmos', 2, 'nőstény', '2023-04-15', '2026-03-08', '900108001000013'),
  ('Ödön', 2, 'hím', NULL, '2026-03-30', NULL),
  ('Pamacs', 3, 'nőstény', '2025-01-20', '2026-04-11', NULL),
  ('Zsömle', 1, 'hím', '2024-07-07', '2026-05-02', '900108001000016'),
  ('Mazsola', 1, 'nőstény', '2025-11-12', '2026-05-19', '900108001000017'),
  ('Szikra', 2, 'nőstény', '2020-02-28', '2026-06-06', '900108001000018'),
  ('Kókusz', 4, 'hím', NULL, '2026-06-25', NULL),
  ('Tódor', 1, 'hím', '2016-03-03', '2026-07-14', '900108001000020'),
  ('Lencse', 2, 'nőstény', '2026-04-02', '2026-08-01', NULL),
  ('Gombóc', 2, 'hím', '2026-04-02', '2026-08-01', '900108001000022'),
  ('Répa', 3, 'hím', '2025-08-30', '2026-09-09', NULL),
  ('Villám', 1, 'hím', '2023-10-10', '2026-10-21', '900108001000024'),
  ('Dió', 1, 'nőstény', '2022-12-24', '2026-11-15', '900108001000025'),
  ('Hópihe', 2, 'nőstény', NULL, '2026-12-19', NULL);

INSERT INTO orokbefogadasok (allat_id, orokbefogado_id, mikor, visszahozta) VALUES
  (1, 1, '2026-03-14', NULL),
  (3, 2, '2026-04-02', '2026-04-20'),
  (3, 4, '2026-06-11', NULL),
  (5, 3, '2026-05-01', NULL),
  (6, 6, '2026-06-20', '2026-08-05'),
  (7, 1, '2026-07-04', NULL),
  (9, 5, '2026-07-30', NULL),
  (12, 4, '2026-09-12', NULL),
  (14, 6, '2026-12-05', NULL);

INSERT INTO kezelesek (allat_id, tipus_id, mikor, ar) VALUES
  (1, 1, '2026-02-05', 6000), (1, 2, '2026-02-05', 9000), (1, 3, '2026-02-05', 7000),
  (2, 1, '2026-02-22', 6000), (2, 3, '2026-02-22', 7000), (2, 6, '2026-04-10', 24000),
  (3, 3, '2026-03-10', 7000), (3, 4, '2026-03-25', 36000), (3, 5, '2026-03-10', 2500),
  (4, 5, '2026-04-01', 2500), (5, 5, '2026-04-12', 2500),
  (6, 1, '2026-05-04', 6500), (6, 2, '2026-05-04', 9500), (6, 3, '2026-05-04', 7000),
  (7, 1, '2026-05-21', 6500), (7, 3, '2026-05-21', 7000), (7, 5, '2026-05-21', 2500),
  (8, 3, '2026-06-08', 7000), (8, 4, '2026-06-30', 38000), (8, 6, '2026-09-02', 24000),
  (10, 1, '2026-07-15', 6500), (10, 3, '2026-07-15', 7000), (10, 6, '2026-08-20', 24000), (10, 5, '2026-07-15', 2500),
  (12, 3, '2026-08-20', 7000), (12, 5, '2026-08-03', 2500), (11, 5, '2026-08-03', 2500),
  (14, 1, '2026-10-22', 6500), (14, 3, '2026-10-22', 7000),
  (15, 3, '2026-11-16', 7000), (15, 5, '2026-11-16', 2500);
