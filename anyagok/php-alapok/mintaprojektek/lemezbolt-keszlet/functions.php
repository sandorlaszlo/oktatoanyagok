<?php

const MUFAJOK = ["blues", "jazz", "pop", "rock"];
const URES_LEMEZ = ["cim" => "", "eloado" => "", "ev" => "", "ar" => "", "mufajok" => []];
const UZENETEK = [
    "felvetel" => "Az új lemez bekerült a készletbe.",
    "szerkesztes" => "A módosítást elmentettük.",
    "torles" => "A lemezt töröltük.",
];

// ---------- Kiírás ----------

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function arFt(float $ar): string {
    return number_format($ar, 0, ",", " ") . " Ft";
}

function hibaOsztaly(array $hibak, string $mezo): string {
    return isset($hibak[$mezo]) ? " is-invalid" : "";
}

function hibaUzenet(array $hibak, string $mezo): string {
    return isset($hibak[$mezo]) ? '<div class="invalid-feedback">' . e($hibak[$mezo]) . "</div>" : "";
}

// ---------- Fájl ----------

function betolt(string $fajl): array {
    if (!file_exists($fajl)) return [];
    return json_decode(file_get_contents($fajl), true, 512, JSON_THROW_ON_ERROR);
}

function ment(string $fajl, array $adatok): void {
    $json = json_encode($adatok, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR);
    file_put_contents($fajl, $json, LOCK_EX);
}

// ---------- Műveletek egy listán ----------

function keresId(array $lista, ?int $id): ?array {
    foreach ($lista as $elem) {
        if ($elem["id"] === $id) return $elem;
    }
    return null;
}

function kovetkezoId(array $lista): int {
    return max([0, ...array_column($lista, "id")]) + 1;
}

function cserelId(array $lista, int $id, array $uj): array {
    return array_map(fn($elem) => $elem["id"] === $id ? [...$elem, ...$uj] : $elem, $lista);
}

function torolId(array $lista, int $id): array {
    return array_values(array_filter($lista, fn($elem) => $elem["id"] !== $id));
}

// ---------- Beérkező adatok ----------

function szoveg(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? trim($ertek) : "";
}

function egesz(array $honnan, string $nev): ?int {
    $szam = filter_var(szoveg($honnan, $nev), FILTER_VALIDATE_INT);
    return $szam === false ? null : $szam;
}

function lemezUrlapbol(array $post): array {
    $adat = [];
    foreach (["cim", "eloado", "ev", "ar"] as $mezo) {
        $adat[$mezo] = szoveg($post, $mezo);
    }
    $jeloltek = $post["mufajok"] ?? [];
    $adat["mufajok"] = is_array($jeloltek) ? array_values(array_intersect(MUFAJOK, $jeloltek)) : [];
    return $adat;
}

// Ellenőrzés után: a számok valódi számok legyenek a fájlban
function mentheto(array $adat): array {
    return [...$adat, "ev" => (int) $adat["ev"], "ar" => (int) $adat["ar"]];
}

// $sajatId: szerkesztéskor a lemez önmagával ne ütközzön
function ellenoriz(array $adat, array $lemezek, ?int $sajatId = null): array {
    $hibak = [];
    $ideiEv = (int) date("Y");
    $ev = egesz($adat, "ev");
    $ar = egesz($adat, "ar");

    if ($adat["cim"] === "") $hibak["cim"] = "A cím kötelező.";
    elseif (mb_strlen($adat["cim"]) > 50) $hibak["cim"] = "A cím legfeljebb 50 karakter lehet.";
    if ($adat["eloado"] === "") $hibak["eloado"] = "Az előadó kötelező.";
    if ($ev === null || $ev < 1950 || $ev > $ideiEv) $hibak["ev"] = "Az év 1950 és $ideiEv közé essen.";
    if ($ar === null || $ar < 500 || $ar > 50000) $hibak["ar"] = "Az ár 500 és 50 000 Ft közötti egész szám legyen.";
    if (!$adat["mufajok"]) $hibak["mufajok"] = "Jelölj be legalább egy műfajt!";

    $kulcs = fn($l) => mb_strtolower($l["cim"] . "|" . $l["eloado"]);
    foreach ($lemezek as $l) {
        if ($l["id"] !== $sajatId && $kulcs($l) === $kulcs($adat)) $hibak["cim"] = "Ez a lemez már szerepel a listában.";
    }
    return $hibak;
}
