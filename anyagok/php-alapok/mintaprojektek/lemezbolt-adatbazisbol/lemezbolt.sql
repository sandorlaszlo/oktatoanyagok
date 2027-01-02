CREATE DATABASE lemezbolt CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE lemezbolt;

CREATE TABLE lemezek (
    id INT PRIMARY KEY AUTO_INCREMENT,
    cim VARCHAR(100) NOT NULL,
    eloado VARCHAR(100) NOT NULL,
    mufaj VARCHAR(30) NOT NULL,
    ev INT NOT NULL,
    ar INT NOT NULL,
    keszlet INT NOT NULL DEFAULT 0
);

INSERT INTO lemezek (id, cim, eloado, mufaj, ev, ar, keszlet) VALUES
(3, 'Éjjeli járat', 'Holdfény Expressz', 'rock', 2024, 5990, 3),
(4, 'Hajnali köd', 'Kovács Trió', 'jazz', 2025, 4490, 8),
(7, 'Forgószél', 'Szélmalom', 'pop', 2023, 6990, 0),
(9, 'Kék óra', 'Holdfény Expressz', 'blues', 2026, 5490, 5),
(12, 'Az "utolsó" villamos', 'O''Hara & Társai', 'rock', 2024, 4990, 2),
(13, 'Menetrend', 'Sínpár', 'pop', 2026, 3990, 6),
(15, 'Peronfény', 'Kovács Trió', 'jazz', 2022, 3490, 1),
(18, 'Nyári menetrend', 'Sínpár', 'pop', 2025, 4290, 0);
