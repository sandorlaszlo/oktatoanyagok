<?php

const BORITOK = "boritok";                            // a képek mappája
const MAX_KEP = 2 * 1024 * 1024;                      // 2 MB
const KEPTIPUSOK = ["image/png" => "png", "image/jpeg" => "jpg", "image/webp" => "webp"];

// ---------- Képek ----------

// Mi a baj a feltöltött képpel? Üres szöveg, ha semmi
function kepHiba(array $fajl): string {
    $kod = $fajl["error"] ?? UPLOAD_ERR_NO_FILE;
    if ($kod === UPLOAD_ERR_NO_FILE) return "Válassz ki egy képet!";
    if ($kod === UPLOAD_ERR_INI_SIZE || $fajl["size"] > MAX_KEP) return "A kép túl nagy, legfeljebb 2 MB lehet.";
    if ($kod !== UPLOAD_ERR_OK) return "A feltöltés nem sikerült, próbáld újra!";
    if (!isset(KEPTIPUSOK[kepTipus($fajl["tmp_name"])])) return "Csak PNG, JPG vagy WebP kép tölthető fel.";
    return "";
}

function kepTipus(string $fajl): string {
    $adatok = getimagesize($fajl);
    return $adatok === false ? "" : $adatok["mime"];
}

function kepMentes(array $fajl, string $mappa): string {
    $nev = bin2hex(random_bytes(8)) . "." . KEPTIPUSOK[kepTipus($fajl["tmp_name"])];
    if (!is_dir($mappa)) mkdir($mappa);
    move_uploaded_file($fajl["tmp_name"], "$mappa/$nev");
    return $nev;
}

function kepTorles(string $nev, string $mappa): void {
    if (file_exists("$mappa/$nev")) unlink("$mappa/$nev");
}

// A lemez borítójának címe. Ha nincs kép, egy közös rajz
function boritoUrl(array $lemez): string {
    return BORITOK . "/" . ($lemez["borito"] ?? "nincs.svg");
}

// ---------- A korábbi részekből ----------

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

function szoveg(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? trim($ertek) : "";
}

function egesz(array $honnan, string $nev): ?int {
    $szam = filter_var(szoveg($honnan, $nev), FILTER_VALIDATE_INT);
    return $szam === false ? null : $szam;
}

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

function betolt(string $fajl): array {
    if (!file_exists($fajl)) return [];
    return json_decode(file_get_contents($fajl), true, 512, JSON_THROW_ON_ERROR);
}

function ment(string $fajl, array $adatok): void {
    $json = json_encode($adatok, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR);
    file_put_contents($fajl, $json, LOCK_EX);
}
