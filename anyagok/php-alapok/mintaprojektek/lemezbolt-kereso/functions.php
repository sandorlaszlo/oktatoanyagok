<?php

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function arFt(float $ar): string {
    return number_format($ar, 0, ",", " ") . " Ft";
}

// Üres szöveg és false: arra a szempontra nem szűrünk
function szur(array $lemezek, string $szoveg, string $melyik, bool $raktaron): array {
    $szoveg = mb_strtolower($szoveg);
    return array_filter($lemezek, fn($l) =>
        ($szoveg === "" || str_contains(mb_strtolower($l["cim"] . " " . $l["eloado"]), $szoveg))
        && ($melyik === "" || in_array($melyik, $l["mufajok"]))
        && (!$raktaron || $l["keszlet"] > 0)
    );
}

// Rendezett másolatot ad vissza, 0-tól számozva
function rendez(array $lemezek, string $szempont): array {
    usort($lemezek, match ($szempont) {
        "ar" => fn($a, $b) => $a["ar"] <=> $b["ar"],
        "uj" => fn($a, $b) => [$b["ev"], $a["cim"]] <=> [$a["ev"], $b["cim"]],
        default => fn($a, $b) => $a["cim"] <=> $b["cim"],
    });
    return $lemezek;
}

// Műfaj => hány lemez, ábécérendben
function mufajSzamok(array $lemezek): array {
    $szamok = array_count_values(array_merge(...array_column($lemezek, "mufajok")));
    ksort($szamok);
    return $szamok;
}
