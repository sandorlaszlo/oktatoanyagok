<?php
require_once "functions.php";

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    session_regenerate_id(true);
    $_SESSION = [];                 // minden eltűnik belőle, de az üzenetnek kell a munkamenet
    uzen("Kiléptél. Viszlát!");
}
header("Location: index.php");
exit;
