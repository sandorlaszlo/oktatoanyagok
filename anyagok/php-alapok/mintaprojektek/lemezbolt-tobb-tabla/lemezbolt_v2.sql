CREATE DATABASE lemezbolt_v2 CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE lemezbolt_v2;

CREATE TABLE eloadok (
    id INT PRIMARY KEY AUTO_INCREMENT,
    nev VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE mufajok (
    id INT PRIMARY KEY AUTO_INCREMENT,
    nev VARCHAR(30) NOT NULL UNIQUE
);

CREATE TABLE lemezek (
    id INT PRIMARY KEY AUTO_INCREMENT,
    cim VARCHAR(100) NOT NULL,
    eloado_id INT NOT NULL,
    ev INT NOT NULL,
    ar INT NOT NULL,
    keszlet INT NOT NULL DEFAULT 0,
    FOREIGN KEY (eloado_id) REFERENCES eloadok(id)
);

CREATE TABLE lemez_mufaj (
    lemez_id INT NOT NULL,
    mufaj_id INT NOT NULL,
    PRIMARY KEY (lemez_id, mufaj_id),
    FOREIGN KEY (lemez_id) REFERENCES lemezek(id) ON DELETE CASCADE,
    FOREIGN KEY (mufaj_id) REFERENCES mufajok(id)
);

CREATE TABLE felhasznalok (
    id INT PRIMARY KEY AUTO_INCREMENT,
    nev VARCHAR(50) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    jelszo VARCHAR(255) NOT NULL,
    szerep VARCHAR(10) NOT NULL DEFAULT 'vevo'
);

CREATE TABLE kivansagok (
    felhasznalo_id INT NOT NULL,
    lemez_id INT NOT NULL,
    PRIMARY KEY (felhasznalo_id, lemez_id),
    FOREIGN KEY (felhasznalo_id) REFERENCES felhasznalok(id) ON DELETE CASCADE,
    FOREIGN KEY (lemez_id) REFERENCES lemezek(id) ON DELETE CASCADE
);

INSERT INTO eloadok (id, nev) VALUES
(1, 'Holdfény Expressz'), (2, 'Kovács Trió'), (3, 'O''Hara & Társai'), (4, 'Sínpár'), (5, 'Szélmalom'), (6, 'Üres Színpad');

INSERT INTO mufajok (id, nev) VALUES (1, 'blues'), (2, 'jazz'), (3, 'pop'), (4, 'rock'), (5, 'népzene');

INSERT INTO lemezek (id, cim, eloado_id, ev, ar, keszlet) VALUES
(3, 'Éjjeli járat', 1, 2024, 5990, 3),
(4, 'Hajnali köd', 2, 2025, 4490, 8),
(7, 'Forgószél', 5, 2023, 6990, 0),
(9, 'Kék óra', 1, 2026, 5490, 5),
(12, 'Az "utolsó" villamos', 3, 2024, 4990, 2),
(13, 'Menetrend', 4, 2026, 3990, 6),
(15, 'Peronfény', 2, 2022, 3490, 1),
(18, 'Nyári menetrend', 4, 2025, 4290, 0);

INSERT INTO lemez_mufaj (lemez_id, mufaj_id) VALUES
(3, 1), (3, 4), (4, 2), (7, 3), (7, 4), (9, 1), (12, 4), (13, 3), (13, 4), (15, 1), (15, 2), (18, 3);

-- Jelszavak: anna@lemezbolt.hu / kekora2027 (admin), bela@pelda.hu / forgoszel8 (vevő)
INSERT INTO felhasznalok (id, nev, email, jelszo, szerep) VALUES
(1, 'Anna', 'anna@lemezbolt.hu', '$2y$10$Axgf7Zs2apCs/FDMY4PIgOOf.LkxwvIsJLpZSigKOUDMN2bK0H1we', 'admin'),
(2, 'Béla', 'bela@pelda.hu', '$2y$10$qwfBvRdAsUkOSBGptSzbQurn3qVgqpvTMQwasWpnlzQ8Woo4H.k9G', 'vevo');

INSERT INTO kivansagok (felhasznalo_id, lemez_id) VALUES (1, 9), (2, 7), (2, 13);
