<?php
// Minden oldal ezzel kezdődik: munkamenet, függvények, kapcsolat, tárak, a belépett felhasználó
session_set_cookie_params(["samesite" => "Lax", "httponly" => true]);
session_start();
require_once "functions.php";
require_once "db.php";
require_once "LemezTar.php";
require_once "FelhasznaloTar.php";

try {
    $kapcsolat = kapcsolat();
} catch (mysqli_sql_exception $e) {
    error_log($e->getMessage());
    http_response_code(503);
    exit("Az oldal most nem elérhető, nézz vissza később!");
}
$lemezTar = new LemezTar($kapcsolat);
$felhasznaloTar = new FelhasznaloTar($kapcsolat);

$en = $felhasznaloTar->keres($_SESSION["ki"] ?? null);          // null, ha senki sincs belépve
