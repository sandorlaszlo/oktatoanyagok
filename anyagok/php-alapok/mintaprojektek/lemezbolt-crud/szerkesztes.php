<?php
require_once "indul.php";
$lemez = $tar->keres(egesz($_GET, "id"));
if ($lemez === null) {
    require "404.php";
    exit;
}
$adat = (array) $lemez;                         // objektumból tömb: ["id" => …, "cim" => …]
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat = lemezUrlapbol($_POST);
    $hibak = ellenoriz($adat, $tar, $lemez->id);

    if (!$hibak) {
        $tar->modosit($lemez->id, $adat);
        uzen("A módosítást elmentettük.");
        header("Location: index.php");
        exit;
    }
}

$oldalcim = "Szerkesztés: $lemez->cim";
require "fejlec.php";
require "urlap.php";
require "lablec.php";
