<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");
$lemez = keresId($lemezek, egesz($_GET, "id"));
if ($lemez === null) {
    require "404.php";
    exit;
}
$adat = $lemez;
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat = lemezUrlapbol($_POST);
    $hibak = ellenoriz($adat, $lemezek, $lemez["id"]);

    if (!$hibak) {
        ment("lemezek.json", cserelId($lemezek, $lemez["id"], mentheto($adat)));
        header("Location: index.php?kesz=szerkesztes");
        exit;
    }
}

$oldalcim = "Szerkesztés: " . $lemez["cim"];
require "fejlec.php";
require "urlap.php";
require "lablec.php";
