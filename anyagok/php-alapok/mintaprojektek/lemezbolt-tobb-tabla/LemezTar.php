<?php

class LemezTar {
    public function __construct(private mysqli $db) {}

    // A lista egyetlen lekérdezéssel: előadó, műfajok, és hogy a felhasználó megjelölte-e
    public function mind(?int $mufajId = null, ?int $felhasznaloId = null): array {
        $szuro = $mufajId === null ? "" : "WHERE l.id IN (SELECT lemez_id FROM lemez_mufaj WHERE mufaj_id = ?)";
        $ertek = $mufajId === null ? [$felhasznaloId] : [$felhasznaloId, $mufajId];
        return $this->db->execute_query("
            SELECT l.id, l.cim, l.ev, l.ar, l.keszlet, e.nev AS eloado,
                GROUP_CONCAT(m.nev ORDER BY m.nev SEPARATOR ', ') AS mufajok,
                MAX(k.lemez_id) IS NOT NULL AS kedvenc
            FROM lemezek l
            JOIN eloadok e ON e.id = l.eloado_id
            LEFT JOIN lemez_mufaj lm ON lm.lemez_id = l.id
            LEFT JOIN mufajok m ON m.id = lm.mufaj_id
            LEFT JOIN kivansagok k ON k.lemez_id = l.id AND k.felhasznalo_id = ?
            $szuro
            GROUP BY l.id, l.cim, l.ev, l.ar, l.keszlet, e.nev
            ORDER BY l.cim
        ", $ertek)->fetch_all(MYSQLI_ASSOC);
    }

    // Szerkesztéshez: a műfajok azonosítói tömbben
    public function keres(int $id): ?array {
        $l = $this->db->execute_query("SELECT * FROM lemezek WHERE id = ?", [$id])->fetch_assoc();
        if ($l === null) return null;
        $m = $this->db->execute_query("SELECT mufaj_id FROM lemez_mufaj WHERE lemez_id = ?", [$id])->fetch_all();
        return [...$l, "mufajok" => array_column($m, 0)];
    }

    // Új lemez, ha az $id null, különben módosítás. A lemez és a műfajai együtt, tranzakcióban
    public function ment(?int $id, array $a): int {
        $ertek = [$a["cim"], $a["eloado_id"], $a["ev"], $a["ar"], $a["keszlet"]];
        $this->db->begin_transaction();
        try {
            if ($id === null) {
                $this->db->execute_query("INSERT INTO lemezek (cim, eloado_id, ev, ar, keszlet) VALUES (?, ?, ?, ?, ?)", $ertek);
                $id = $this->db->insert_id;
            } else {
                $this->db->execute_query("UPDATE lemezek SET cim = ?, eloado_id = ?, ev = ?, ar = ?, keszlet = ? WHERE id = ?", [...$ertek, $id]);
                $this->db->execute_query("DELETE FROM lemez_mufaj WHERE lemez_id = ?", [$id]);
            }
            $stmt = $this->db->prepare("INSERT INTO lemez_mufaj (lemez_id, mufaj_id) VALUES (?, ?)");
            foreach ($a["mufajok"] as $m) $stmt->execute([$id, $m]);
            $this->db->commit();
            return $id;
        } catch (mysqli_sql_exception $e) {
            $this->db->rollback();
            throw $e;
        }
    }

    public function torol(int $id): void {
        $this->db->execute_query("DELETE FROM lemezek WHERE id = ?", [$id]);      // a műfajsorok és a kívánságok vele mennek
    }

    public function eloadok(): array {
        return $this->db->query("SELECT id, nev FROM eloadok ORDER BY nev")->fetch_all(MYSQLI_ASSOC);
    }

    public function mufajok(): array {
        return $this->db->query("SELECT id, nev FROM mufajok ORDER BY nev")->fetch_all(MYSQLI_ASSOC);
    }

    // Ha rajta van a listán, leveszi, ha nincs, felteszi. Nem létező lemezre nem csinál semmit
    public function kivansagValt(int $felhasznaloId, int $lemezId): void {
        $this->db->execute_query("DELETE FROM kivansagok WHERE felhasznalo_id = ? AND lemez_id = ?", [$felhasznaloId, $lemezId]);
        if ($this->db->affected_rows > 0) return;
        $this->db->execute_query("INSERT INTO kivansagok (felhasznalo_id, lemez_id) SELECT ?, id FROM lemezek WHERE id = ?", [$felhasznaloId, $lemezId]);
    }
}
