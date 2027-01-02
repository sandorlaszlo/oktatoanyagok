<?php
session_start();
$_SESSION["kosar"] ??= [];        // id => darab

// ---------- Kosár ----------

function kosarban(int $id): int {
    return $_SESSION["kosar"][$id] ?? 0;
}

function kosarbaTesz(int $id, int $db): void {
    if ($db > 0) $_SESSION["kosar"][$id] = $db;
    else unset($_SESSION["kosar"][$id]);
}

// A kosár sorai: a lemez minden adata, mellette a darab és a sor összege
function kosarTetelek(array $lemezek): array {
    $tetelek = [];
    foreach ($_SESSION["kosar"] as $id => $db) {
        $lemez = keresId($lemezek, $id);
        if ($lemez === null) continue;        // közben törölték a boltból
        $tetelek[] = [...$lemez, "db" => $db, "osszeg" => $lemez["ar"] * $db];
    }
    return $tetelek;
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

// ---------- A korábbi részekből ----------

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

function betolt(string $fajl): array {
    if (!file_exists($fajl)) return [];
    return json_decode(file_get_contents($fajl), true, 512, JSON_THROW_ON_ERROR);
}

function ment(string $fajl, array $adatok): void {
    $json = json_encode($adatok, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR);
    file_put_contents($fajl, $json, LOCK_EX);
}
