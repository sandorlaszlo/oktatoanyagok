<?php
require_once "Lemez.php";

// Minden, ami a lemezek tárolásáról szól
class LemezTar {
    public function __construct(private mysqli $db) {}

    public function mind(): array {
        $sorok = $this->db->query("SELECT * FROM lemezek ORDER BY cim")->fetch_all(MYSQLI_ASSOC);
        return array_map(fn($sor) => Lemez::tombbol($sor), $sorok);
    }

    public function keres(?int $id): ?Lemez {
        $sor = $this->db->execute_query("SELECT * FROM lemezek WHERE id = ?", [$id])->fetch_assoc();
        return $sor ? Lemez::tombbol($sor) : null;
    }

    // Az új sor azonosítóját adja vissza
    public function uj(array $a): int {
        $this->db->execute_query(
            "INSERT INTO lemezek (cim, eloado, mufaj, ev, ar, keszlet) VALUES (?, ?, ?, ?, ?, ?)",
            [$a["cim"], $a["eloado"], $a["mufaj"], $a["ev"], $a["ar"], $a["keszlet"]]
        );
        return $this->db->insert_id;
    }

    public function modosit(int $id, array $a): void {
        $this->db->execute_query(
            "UPDATE lemezek SET cim = ?, eloado = ?, mufaj = ?, ev = ?, ar = ?, keszlet = ? WHERE id = ?",
            [$a["cim"], $a["eloado"], $a["mufaj"], $a["ev"], $a["ar"], $a["keszlet"], $id]
        );
    }

    // Igaz, ha volt mit törölni
    public function torol(int $id): bool {
        $this->db->execute_query("DELETE FROM lemezek WHERE id = ?", [$id]);
        return $this->db->affected_rows > 0;
    }

    // Szerepel-e már? Szerkesztéskor a $kiveve a lemez saját azonosítója
    public function van(string $cim, string $eloado, ?int $kiveve = null): bool {
        $e = $this->db->execute_query("SELECT 1 FROM lemezek WHERE cim = ? AND eloado = ? AND id <> ?", [$cim, $eloado, $kiveve ?? 0]);
        return $e->num_rows > 0;
    }
}
