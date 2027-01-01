<?php

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function arFt(float $ar): string {
    return number_format($ar, 0, ",", " ") . " Ft";
}

// Hiányzó fájlnál és hibás JSON-nál is kivételt dob
function betolt(string $fajl): array {
    if (!file_exists($fajl)) {
        throw new Exception("Nincs ilyen fájl: $fajl");
    }
    return json_decode(file_get_contents($fajl), true, flags: JSON_THROW_ON_ERROR);
}

// Mi a baj a rendeléssel? null, ha minden rendben
function ellenoriz(array $r): ?string {
    foreach (["vevo", "lemez", "ar", "db"] as $kulcs) {
        if (!isset($r[$kulcs])) {
            return "hiányzik: $kulcs";
        }
    }
    if (!is_int($r["ar"]) || !is_int($r["db"])) {
        return "az ár és a darabszám egész szám legyen";
    }
    if ($r["db"] < 1) {
        return "hibás darabszám ({$r["db"]})";
    }
    return null;
}
