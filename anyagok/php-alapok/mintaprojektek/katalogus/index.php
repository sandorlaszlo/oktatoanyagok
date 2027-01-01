<?php
require_once "functions.php";
$lemezek = require "adatok.php";
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Lemezbolt – katalógus</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="h3">Katalógus</h1>

        <?php if (!$lemezek): ?>
            <div class="alert alert-info">Jelenleg nincs lemez a boltban.</div>
        <?php else: ?>
            <div class="row row-cols-2 row-cols-lg-4 g-3">
                <?php foreach ($lemezek as $lemez): ?>
                    <?php require "kartya.php" ?>
                <?php endforeach ?>
            </div>

            <h2 class="h5 mt-4">Árlista</h2>
            <table class="table table-sm bg-white">
                <thead>
                    <tr><th>Cím</th><th>Előadó</th><th class="text-end">Ár</th></tr>
                </thead>
                <tbody>
                    <?php foreach ($lemezek as $lemez): ?>
                        <tr>
                            <td><?= e($lemez["cim"]) ?></td>
                            <td><?= e($lemez["eloado"]) ?></td>
                            <td class="text-end"><?= arFt($lemez["ar"]) ?></td>
                        </tr>
                    <?php endforeach ?>
                </tbody>
            </table>
        <?php endif ?>
    </div>
</body>
</html>
