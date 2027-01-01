<?php
// Adatok: később fájlból, majd adatbázisból jönnek
$bolt = "Lemezbolt";
$lemez = "Éjjeli járat";
$eloado = "Holdfény Expressz";
$ar = 5990;
$kedvezmeny = 20;                       // százalék

// Számolás
$akciosAr = $ar * (100 - $kedvezmeny) / 100;
$ev = date("Y");                        // az aktuális év, a szerver órája szerint
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= $bolt ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="mb-4"><?= $bolt ?></h1>

        <div class="card shadow-sm">
            <div class="card-body">
                <span class="badge bg-danger">-<?= $kedvezmeny ?>%</span>
                <h2 class="card-title h4 mt-2"><?= $lemez ?></h2>
                <p class="text-body-secondary"><?= $eloado ?></p>
                <p class="mb-0"><s><?= $ar ?> Ft</s> <b><?= $akciosAr ?> Ft</b></p>
            </div>
        </div>

        <footer class="text-body-secondary small mt-4">&copy; <?= $ev ?> <?= $bolt ?></footer>
    </div>
</body>
</html>
