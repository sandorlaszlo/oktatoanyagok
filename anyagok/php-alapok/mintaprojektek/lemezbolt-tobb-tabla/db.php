<?php

function kapcsolat(): mysqli {
    $c = require "config.php";
    $db = new mysqli($c["host"], $c["felhasznalo"], $c["jelszo"], $c["adatbazis"]);
    $db->set_charset("utf8mb4");
    return $db;
}
