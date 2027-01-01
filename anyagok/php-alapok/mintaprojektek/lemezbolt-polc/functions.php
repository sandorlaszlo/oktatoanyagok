<?php

// ---------- Formázás ----------

function arFt(float $ar): string {
    return number_format($ar, 0, ",", " ") . " Ft";
}

// A null azt jelenti, hogy még nincs értékelés
function csillagok(?float $ertekeles, int $max = 5): string {
    if ($ertekeles === null) {
        return "még nincs értékelés";
    }
    $teli = (int) round($ertekeles);
    return str_repeat("★", $teli) . str_repeat("☆", $max - $teli);
}

function jelveny(string $szoveg, string $szin): string {
    return "<span class='badge text-bg-$szin'>$szoveg</span>";
}

function keszletJelveny(int $db): string {
    return match (true) {
        $db === 0 => jelveny("Elfogyott", "secondary"),
        $db <= 3 => jelveny("Utolsó $db db", "warning"),
        default => jelveny("Raktáron", "success"),
    };
}

// ---------- Számolás ----------

function keszletErtek(array $lemezek): int {
    $ertek = 0;
    foreach ($lemezek as $lemez) {
        $ertek += $lemez["ar"] * $lemez["keszlet"];
    }
    return $ertek;
}

// A legolcsóbb, raktáron lévő lemez, vagy null, ha nincs ilyen
function legolcsobbLemez(array $lemezek): ?array {
    $legjobb = null;
    foreach ($lemezek as $lemez) {
        if ($lemez["keszlet"] === 0) {
            continue;
        }
        if ($legjobb === null || $lemez["ar"] < $legjobb["ar"]) {
            $legjobb = $lemez;
        }
    }
    return $legjobb;
}
