<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");
$adat = URES_LEMEZ;
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat = lemezUrlapbol($_POST);
    $hibak = ellenoriz($adat, $lemezek);

    if (!$hibak) {
        $lemezek[] = ["id" => kovetkezoId($lemezek), ...mentheto($adat)];
        ment("lemezek.json", $lemezek);
        header("Location: index.php?kesz=felvetel");
        exit;
    }
}

$oldalcim = "Új lemez";
require "fejlec.php";
require "urlap.php";
require "lablec.php";
