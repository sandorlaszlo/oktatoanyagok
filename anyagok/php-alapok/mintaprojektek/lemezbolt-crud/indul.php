<?php
// Minden oldal ezzel kezdődik: munkamenet, függvények, kapcsolat, tár
session_start();
require_once "functions.php";
require_once "db.php";
require_once "LemezTar.php";

try {
    $tar = new LemezTar(kapcsolat());
} catch (mysqli_sql_exception $e) {
    error_log($e->getMessage());
    http_response_code(503);
    exit("Az oldal most nem elérhető, nézz vissza később!");
}
