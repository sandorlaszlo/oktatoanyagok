<?php

const MUFAJOK = ["blues", "jazz", "pop", "rock"];
const URES_LEMEZ = ["cim" => "", "eloado" => "", "mufaj" => "", "ev" => "", "ar" => "", "keszlet" => ""];

// ---------- Kiírás ----------

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function hibaOsztaly(array $hibak, string $mezo): string {
    return isset($hibak[$mezo]) ? " is-invalid" : "";
}

function hibaUzenet(array $hibak, string $mezo): string {
    return isset($hibak[$mezo]) ? '<div class="invalid-feedback">' . e($hibak[$mezo]) . "</div>" : "";
}

// ---------- Üzenet a következő oldalnak ----------

function uzen(string $szoveg): void {
    $_SESSION["uzenet"] = $szoveg;
}

function uzenet(): ?string {
    $szoveg = $_SESSION["uzenet"] ?? null;
    unset($_SESSION["uzenet"]);
    return $szoveg;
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
    foreach (array_keys(URES_LEMEZ) as $mezo) $adat[$mezo] = szoveg($post, $mezo);
    return $adat;
}

// $sajatId: szerkesztéskor a lemez önmagával ne ütközzön
function ellenoriz(array $adat, LemezTar $tar, ?int $sajatId = null): array {
    $hibak = [];
    $ideiEv = (int) date("Y");
    $ev = egesz($adat, "ev");
    $ar = egesz($adat, "ar");
    $keszlet = egesz($adat, "keszlet");

    if ($adat["cim"] === "") $hibak["cim"] = "A cím kötelező.";
    elseif (mb_strlen($adat["cim"]) > 100) $hibak["cim"] = "A cím legfeljebb 100 karakter lehet.";
    if ($adat["eloado"] === "") $hibak["eloado"] = "Az előadó kötelező.";
    elseif (mb_strlen($adat["eloado"]) > 100) $hibak["eloado"] = "Az előadó legfeljebb 100 karakter lehet.";
    if (!in_array($adat["mufaj"], MUFAJOK, true)) $hibak["mufaj"] = "Válassz műfajt!";
    if ($ev === null || $ev < 1950 || $ev > $ideiEv) $hibak["ev"] = "Az év 1950 és $ideiEv közé essen.";
    if ($ar === null || $ar < 500 || $ar > 50000) $hibak["ar"] = "Az ár 500 és 50 000 Ft közötti egész szám legyen.";
    if ($keszlet === null || $keszlet < 0 || $keszlet > 1000) $hibak["keszlet"] = "A készlet 0 és 1000 közötti egész szám legyen.";

    if (!$hibak && $tar->van($adat["cim"], $adat["eloado"], $sajatId)) $hibak["cim"] = "Ez a lemez már szerepel a listában.";
    return $hibak;
}
