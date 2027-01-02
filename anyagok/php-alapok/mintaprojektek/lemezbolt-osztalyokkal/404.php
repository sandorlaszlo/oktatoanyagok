<?php
require_once "functions.php";
http_response_code(404);

$oldalcim = "Nincs ilyen oldal";
require "fejlec.php";
?>

<h1 class="h3">Ezt nem találjuk</h1>
<p>Lehet, hogy a lemezt már törölték, vagy hibás a cím.</p>
<p><a class="btn btn-dark" href="index.php">Minden lemez</a></p>

<?php require "lablec.php" ?>
