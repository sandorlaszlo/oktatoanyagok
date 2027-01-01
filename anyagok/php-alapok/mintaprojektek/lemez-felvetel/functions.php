<?php

const MUFAJOK = ["blues", "jazz", "pop", "rock"];
const URES_LEMEZ = ["cim" => "", "eloado" => "", "ev" => "", "ar" => "", "mufajok" => [], "leiras" => ""];

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function betolt(string $fajl): array {
    if (!file_exists($fajl)) return [];
    return json_decode(file_get_contents($fajl), true, 512, JSON_THROW_ON_ERROR);
}

function szoveg(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? trim($ertek) : "";
}

function egesz(array $honnan, string $nev): ?int {
    $szam = filter_var(szoveg($honnan, $nev), FILTER_VALIDATE_INT);
    return $szam === false ? null : $szam;
}

// ---------- Új lemez ----------

// Csak az ismert mezőket vesszük ki. A számok itt még szövegek: így írjuk vissza őket, ha hiba van
function lemezUrlapbol(array $post): array {
    $adat = [];
    foreach (["cim", "eloado", "ev", "ar", "leiras"] as $mezo) {
        $adat[$mezo] = szoveg($post, $mezo);
    }
    $jeloltek = $post["mufajok"] ?? [];
    $adat["mufajok"] = is_array($jeloltek) ? array_values(array_intersect(MUFAJOK, $jeloltek)) : [];
    return $adat;
}

// Mező => üzenet. Üres tömb: minden rendben
function ellenoriz(array $adat, array $lemezek): array {
    $hibak = [];
    $ideiEv = (int) date("Y");
    $ev = egesz($adat, "ev");
    $ar = egesz($adat, "ar");

    if ($adat["cim"] === "") $hibak["cim"] = "A cím kötelező.";
    elseif (mb_strlen($adat["cim"]) > 50) $hibak["cim"] = "A cím legfeljebb 50 karakter lehet.";
    elseif (vanMar($lemezek, $adat)) $hibak["cim"] = "Ez a lemez már szerepel a listában.";

    if ($adat["eloado"] === "") $hibak["eloado"] = "Az előadó kötelező.";

    if ($ev === null || $ev < 1950 || $ev > $ideiEv) $hibak["ev"] = "Az év 1950 és $ideiEv közé essen.";

    if ($ar === null || $ar < 500 || $ar > 50000) $hibak["ar"] = "Az ár 500 és 50 000 Ft közötti egész szám legyen.";

    if (!$adat["mufajok"]) $hibak["mufajok"] = "Jelölj be legalább egy műfajt!";

    if (mb_strlen($adat["leiras"]) > 200) $hibak["leiras"] = "A leírás legfeljebb 200 karakter lehet.";

    return $hibak;
}

// Van már ilyen című lemeze ennek az előadónak?
function vanMar(array $lemezek, array $adat): bool {
    $kulcs = fn($l) => mb_strtolower($l["cim"] . "|" . $l["eloado"]);
    return in_array($kulcs($adat), array_map($kulcs, $lemezek), true);
}

// ---------- Hibák az űrlapban ----------

function hibaOsztaly(array $hibak, string $mezo): string {
    return isset($hibak[$mezo]) ? " is-invalid" : "";
}

function hibaUzenet(array $hibak, string $mezo): string {
    return isset($hibak[$mezo]) ? '<div class="invalid-feedback">' . e($hibak[$mezo]) . "</div>" : "";
}
