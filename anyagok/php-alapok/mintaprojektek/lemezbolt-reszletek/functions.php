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

function szoveg(array $honnan, string $nev): string {
    $ertek = $honnan[$nev] ?? "";
    return is_string($ertek) ? trim($ertek) : "";
}

function egesz(array $honnan, string $nev): ?int {
    $szam = filter_var(szoveg($honnan, $nev), FILTER_VALIDATE_INT);
    return $szam === false ? null : $szam;
}

// ---------- Címek ----------

// A címsorban lévő szűrők, az üresek nélkül
function szurok(): array {
    return array_filter(["q" => szoveg($_GET, "q"), "mufaj" => szoveg($_GET, "mufaj")], fn($x) => $x !== "");
}

function listaCim(): string {
    return szurok() ? "index.php?" . http_build_query(szurok()) : "index.php";
}

function reszletekCim(int $id): string {
    return "reszletek.php?" . http_build_query(["id" => $id, ...szurok()]);
}

// ---------- Lemezek ----------

// Az adott azonosítójú elem, vagy null
function keresId(array $lista, ?int $id): ?array {
    foreach ($lista as $elem) {
        if ($elem["id"] === $id) return $elem;
    }
    return null;
}

function szur(array $lemezek, string $q, string $mufaj): array {
    $q = mb_strtolower($q);
    return array_filter($lemezek, fn($l) =>
        ($q === "" || str_contains(mb_strtolower($l["cim"] . " " . $l["eloado"]), $q))
        && ($mufaj === "" || in_array($mufaj, $l["mufajok"]))
    );
}
