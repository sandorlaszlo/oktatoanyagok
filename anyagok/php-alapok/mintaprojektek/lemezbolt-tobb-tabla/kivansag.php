<?php
require_once "indul.php";
kellBelepes();

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $lemezTar->kivansagValt($en["id"], egesz($_POST, "lemez") ?? 0);
}
header("Location: index.php");
exit;
