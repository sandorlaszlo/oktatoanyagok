<?php

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function arFt(float $ar): string {
    return number_format($ar, 0, ",", " ") . " Ft";
}

function betolt(string $fajl): array {
    if (!file_exists($fajl)) return [];
    return json_decode(file_get_contents($fajl), true, 512, JSON_THROW_ON_ERROR);
}

// ---------- Beérkező adatok ----------

// Szöveg a szélső szóközök nélkül. Ha hiányzik vagy tömb jött: üres szöveg
function szoveg(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? trim($ertek) : "";
}

// Egész szám. Ha üres, hiányzik vagy nem szám: null
function egesz(array $honnan, string $nev): ?int {
    $szam = filter_var(szoveg($honnan, $nev), FILTER_VALIDATE_INT);
    return $szam === false ? null : $szam;
}

// A mostani paraméterek, néhány cseréjével. A null értékű paraméter kimarad
function lapcim(array $valtozas): string {
    return "?" . http_build_query([...$_GET, ...$valtozas]);
}

// ---------- Lemezek ----------

// Üres szöveg, null és false: arra a szempontra nem szűrünk
function szur(array $lemezek, string $q, string $mufaj, ?int $maxAr, bool $raktaron): array {
    $q = mb_strtolower($q);
    return array_filter($lemezek, fn($l) =>
        ($q === "" || str_contains(mb_strtolower($l["cim"] . " " . $l["eloado"]), $q))
        && ($mufaj === "" || in_array($mufaj, $l["mufajok"]))
        && ($maxAr === null || $l["ar"] <= $maxAr)
        && (!$raktaron || $l["keszlet"] > 0)
    );
}

function rendez(array $lemezek, string $szempont): array {
    usort($lemezek, match ($szempont) {
        "ar" => fn($a, $b) => $a["ar"] <=> $b["ar"],
        "uj" => fn($a, $b) => $b["ev"] <=> $a["ev"],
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
