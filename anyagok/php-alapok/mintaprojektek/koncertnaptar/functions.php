<?php

const HONAPOK = [1 => "január", "február", "március", "április", "május", "június", "július", "augusztus", "szeptember", "október", "november", "december"];
const NAPOK = [1 => "hétfő", "kedd", "szerda", "csütörtök", "péntek", "szombat", "vasárnap"];

function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function betolt(string $fajl): array {
    if (!file_exists($fajl)) {
        return [];
    }
    return json_decode(file_get_contents($fajl), true, flags: JSON_THROW_ON_ERROR);
}

// ---------- Dátumok: bemenet mindig éééé-hh-nn ----------

// "2027. március"
function honap(string $datum): string {
    $ido = strtotime($datum);
    return date("Y. ", $ido) . HONAPOK[date("n", $ido)];
}

// "március 15., hétfő"
function magyarDatum(string $datum): string {
    $ido = strtotime($datum);
    return HONAPOK[date("n", $ido)] . date(" j., ", $ido) . NAPOK[date("N", $ido)];
}

function napokSzama(string $tol, string $ig): int {
    return (int) (new DateTime($tol))->diff(new DateTime($ig))->format("%r%a");
}

// Rendezőkulcs: az ékezetes betűk a magyar ábécé szerinti helyükre kerülnek
function abc(string $szoveg): string {
    return strtr(mb_strtolower($szoveg), [
        "á" => "a", "é" => "e", "í" => "i", "ó" => "o", "ú" => "u",
        "ö" => "o~", "ő" => "o~", "ü" => "u~", "ű" => "u~",
    ]);
}
