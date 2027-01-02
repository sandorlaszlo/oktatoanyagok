<?php
require_once "Lemez.php";

// Minden, ami a lemezek tárolásáról és kereséséről szól
class LemezTar {
    public function __construct(private mysqli $db) {}

    public function keres(?int $id): ?Lemez {
        $sor = $this->db->execute_query("SELECT * FROM lemezek WHERE id = ?", [$id])->fetch_assoc();
        return $sor ? Lemez::tombbol($sor) : null;
    }

    // Az üres feltétel kikapcsolva
    public function szurt(string $q = "", string $mufaj = ""): array {
        $felt = [];
        $ertek = [];
        if ($q !== "") {
            $felt[] = "(cim LIKE ? OR eloado LIKE ?)";
            array_push($ertek, "%$q%", "%$q%");
        }
        if ($mufaj !== "") {
            $felt[] = "mufaj = ?";
            $ertek[] = $mufaj;
        }
        $where = $felt ? "WHERE " . implode(" AND ", $felt) : "";
        return $this->lista("SELECT * FROM lemezek $where ORDER BY cim", $ertek);
    }

    // műfaj => darabszám
    public function mufajok(): array {
        $sorok = $this->db->query("SELECT mufaj, COUNT(*) AS db FROM lemezek GROUP BY mufaj ORDER BY mufaj");
        return array_column($sorok->fetch_all(MYSQLI_ASSOC), "db", "mufaj");
    }

    public function hasonlok(Lemez $lemez): array {
        return $this->lista("SELECT * FROM lemezek WHERE mufaj = ? AND id <> ? ORDER BY cim", [$lemez->mufaj, $lemez->id]);
    }

    private function lista(string $sql, array $ertek): array {
        $sorok = $this->db->execute_query($sql, $ertek)->fetch_all(MYSQLI_ASSOC);
        return array_map(fn($sor) => Lemez::tombbol($sor), $sorok);
    }
}
