<?php
require_once "functions.php";
$lemezek = require "adatok.php";

$osszertek = keszletErtek($lemezek);
$legolcsobb = legolcsobbLemez($lemezek);
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Lemezbolt</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="h3">Lemezbolt</h1>
        <?php if ($legolcsobb): ?>
            <p>A legjobb vétel ma: <b><?= $legolcsobb["cim"] ?></b>, <?= arFt($legolcsobb["ar"]) ?></p>
        <?php endif ?>

        <ul class="list-group">
            <?php foreach ($lemezek as $lemez): ?>
                <li class="list-group-item d-flex justify-content-between align-items-center">
                    <div>
                        <b><?= $lemez["cim"] ?></b> <small class="text-body-secondary"><?= $lemez["eloado"] ?></small><br>
                        <span class="text-warning"><?= csillagok($lemez["ertekeles"]) ?></span>
                        <?= keszletJelveny($lemez["keszlet"]) ?>
                    </div>
                    <span><?= arFt($lemez["ar"]) ?></span>
                </li>
            <?php endforeach ?>
        </ul>

        <p class="small text-body-secondary mt-3">A teljes készlet értéke: <?= arFt($osszertek) ?></p>
    </div>
</body>
</html>
