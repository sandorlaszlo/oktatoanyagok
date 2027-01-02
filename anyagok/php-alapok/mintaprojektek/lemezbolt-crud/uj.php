<?php
require_once "indul.php";
$adat = URES_LEMEZ;
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat = lemezUrlapbol($_POST);
    $hibak = ellenoriz($adat, $tar);

    if (!$hibak) {
        $tar->uj($adat);
        uzen("Az új lemez bekerült a készletbe.");
        header("Location: index.php");
        exit;
    }
}

$oldalcim = "Új lemez";
require "fejlec.php";
require "urlap.php";
require "lablec.php";
