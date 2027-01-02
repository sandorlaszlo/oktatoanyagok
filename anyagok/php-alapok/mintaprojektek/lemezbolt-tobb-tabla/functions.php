<?php

const URES_LEMEZ = ["cim" => "", "eloado_id" => "", "ev" => "", "ar" => "", "keszlet" => "0", "mufajok" => []];

// ---------- Jogosultság. Az $en változót az indul.php állítja be ----------

function admin(): bool {
    return ($GLOBALS["en"]["szerep"] ?? "") === "admin";
}

function kellBelepes(): void {
    if ($GLOBALS["en"] !== null) return;
    uzen("Ehhez előbb lépj be!");
    header("Location: belepes.php");
    exit;
}

function kellAdmin(): void {
    kellBelepes();
    if (!admin()) hibaOldal(403, "Ehhez nincs jogod.");
}

function hibaOldal(int $kod, string $oldalcim): void {
    global $en;                                       // a fejlec.php-nak is kell
    http_response_code($kod);
    require "fejlec.php";
    echo '<h1 class="h3">', e($oldalcim), '</h1><p><a class="btn btn-dark" href="index.php">Vissza a főoldalra</a></p>';
    require "lablec.php";
    exit;
}

// ---------- Lemez űrlapja ----------

function lemezUrlapbol(array $post): array {
    $adat = [];
    foreach (["cim", "eloado_id", "ev", "ar", "keszlet"] as $mezo) $adat[$mezo] = szoveg($post, $mezo);
    $adat["mufajok"] = array_values(array_unique(array_map("intval", (array) ($post["mufajok"] ?? []))));
    return $adat;
}

function ellenoriz(array $adat, array $eloadoIdk, array $mufajIdk): array {
    $hibak = [];
    $ev = egesz($adat, "ev");
    $ar = egesz($adat, "ar");
    $keszlet = egesz($adat, "keszlet");

    if ($adat["cim"] === "" || mb_strlen($adat["cim"]) > 100) $hibak["cim"] = "A cím kötelező, legfeljebb 100 karakter.";
    if (!in_array($adat["eloado_id"], $eloadoIdk)) $hibak["eloado_id"] = "Válassz előadót!";
    if ($ev === null || $ev < 1950 || $ev > (int) date("Y")) $hibak["ev"] = "Az év 1950 és az idei év közé essen.";
    if ($ar === null || $ar < 500 || $ar > 50000) $hibak["ar"] = "Az ár 500 és 50 000 Ft közötti egész szám legyen.";
    if ($keszlet === null || $keszlet < 0 || $keszlet > 1000) $hibak["keszlet"] = "A készlet 0 és 1000 közötti egész szám legyen.";
    if (!$adat["mufajok"] || array_diff($adat["mufajok"], $mufajIdk)) $hibak["mufajok"] = "Jelölj be legalább egy műfajt!";
    return $hibak;
}

// ---------- A korábbi részekből ----------

function mezo(string $felirat, string $nev, string $tipus, array $adat, array $hibak): string {
    $ertek = $tipus === "password" ? "" : e($adat[$nev] ?? "");
    $osztaly = isset($hibak[$nev]) ? " is-invalid" : "";
    $hiba = isset($hibak[$nev]) ? '<div class="invalid-feedback">' . e($hibak[$nev]) . "</div>" : "";
    return <<<HTML
        <div class="mb-3">
            <label class="form-label" for="$nev">$felirat</label>
            <input class="form-control$osztaly" id="$nev" name="$nev" type="$tipus" value="$ertek">
            $hiba
        </div>
    HTML;
}

function uzen(string $szoveg): void {
    $_SESSION["uzenet"] = $szoveg;
}

function uzenet(): ?string {
    $szoveg = $_SESSION["uzenet"] ?? null;
    unset($_SESSION["uzenet"]);
    return $szoveg;
}

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function arFt(float $ar): string {
    return number_format($ar, 0, ",", " ") . " Ft";
}

function szoveg(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? trim($ertek) : "";
}

function egesz(array $honnan, string $nev): ?int {
    $szam = filter_var(szoveg($honnan, $nev), FILTER_VALIDATE_INT);
    return $szam === false ? null : $szam;
}

function jelszo(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? $ertek : "";
}
