<?php

// Szöveg kiírása HTML-be: minden változóból jövő szöveg elé kell
function e(?string $szoveg): string {
    return htmlspecialchars($szoveg ?? "");
}

function arFt(float $ar): string {
    return number_format($ar, 0, ",", " ") . " Ft";
}

// HTML-t ad vissza, ezért belül védi meg a szöveget
function jelveny(string $szoveg, string $szin): string {
    return "<span class='badge text-bg-$szin'>" . e($szoveg) . "</span>";
}

function keszletJelveny(int $db): string {
    return match (true) {
        $db === 0 => jelveny("Elfogyott", "secondary"),
        $db <= 3 => jelveny("$db db", "warning"),
        default => jelveny("Van", "success"),
    };
}
