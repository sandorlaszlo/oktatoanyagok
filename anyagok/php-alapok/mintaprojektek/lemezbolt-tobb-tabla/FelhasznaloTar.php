<?php

class FelhasznaloTar {
    public function __construct(private mysqli $db) {}

    // A lenyomatot nem adjuk ki: az oldalaknak nincs rá szükségük
    public function keres(?int $id): ?array {
        return $this->db->execute_query("SELECT id, nev, email, szerep FROM felhasznalok WHERE id = ?", [$id])->fetch_assoc();
    }

    // A felhasználó, vagy null. Kívülről nem derül ki, hogy a cím vagy a jelszó volt-e rossz
    public function beleptet(string $email, string $jelszo): ?array {
        $f = $this->db->execute_query("SELECT id, jelszo FROM felhasznalok WHERE email = ?", [$email])->fetch_assoc();
        if ($f === null || !password_verify($jelszo, $f["jelszo"])) return null;
        return $this->keres($f["id"]);
    }

    // Az új azonosító, vagy null, ha foglalt az e-mail-cím
    public function uj(string $nev, string $email, string $jelszo): ?int {
        try {
            $this->db->execute_query("INSERT INTO felhasznalok (nev, email, jelszo) VALUES (?, ?, ?)",
                [$nev, $email, password_hash($jelszo, PASSWORD_DEFAULT)]);
            return $this->db->insert_id;
        } catch (mysqli_sql_exception $e) {
            if ($e->getCode() !== 1062) throw $e;
            return null;
        }
    }
}
