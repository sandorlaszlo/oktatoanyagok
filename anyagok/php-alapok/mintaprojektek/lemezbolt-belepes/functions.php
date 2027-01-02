<?php
session_set_cookie_params(["samesite" => "Lax", "httponly" => true]);
session_start();

// ---------- Felhasználó ----------

function beleptet(array $felhasznalok, string $email, string $jelszo): ?array {
    foreach ($felhasznalok as $f) {
        if ($f["email"] === $email && password_verify($jelszo, $f["jelszo"])) return $f;
    }
    return null;
}

// A belépett felhasználó, vagy null. Egy kérésen belül csak egyszer olvassa be a fájlt
function felhasznalo(): ?array {
    static $ki = false;
    if ($ki === false) $ki = keresId(betolt("felhasznalok.json"), $_SESSION["ki"] ?? null);
    return $ki;
}

function admin(): bool {
    return (felhasznalo()["szerep"] ?? "") === "admin";
}

function kellBelepes(): void {
    if (felhasznalo() !== null) return;
    $_SESSION["vissza"] = $_SERVER["REQUEST_URI"];
    uzen("Ehhez előbb lépj be!");
    header("Location: belepes.php");
    exit;
}

function kellAdmin(): void {
    kellBelepes();
    if (!admin()) hibaOldal(403, "Ehhez nincs jogod.");
}

function hibaOldal(int $kod, string $oldalcim): void {
    http_response_code($kod);
    require "fejlec.php";
    echo '<h1 class="h3">', e($oldalcim), '</h1><p><a class="btn btn-dark" href="index.php">Vissza a főoldalra</a></p>';
    require "lablec.php";
    exit;
}

// ---------- Űrlap ----------

// Egy mező a feliratával és a hibaüzenetével. Jelszót sosem ír vissza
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

// A jelszót nem trimeljük: a szóköz is lehet része
function jelszo(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? $ertek : "";
}

// ---------- A korábbi részekből ----------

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
