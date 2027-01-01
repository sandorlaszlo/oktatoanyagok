<?php
require_once "functions.php";
$lemezek = require "adatok.php";

// ---------- Beállítások (a 10. részben űrlapból jönnek) ----------
$keresett = "";
$mufaj = "rock";
$csakRaktaron = true;
$rendezes = "ar";             // ar, uj vagy cim

// ---------- A lista előállítása ----------
$mufajok = mufajSzamok($lemezek);          // még a teljes listából!
$talalatok = rendez(szur($lemezek, $keresett, $mufaj, $csakRaktaron), $rendezes);
$atlag = $talalatok ? array_sum(array_column($talalatok, "ar")) / count($talalatok) : 0;
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Lemezbolt – kereső</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="h3">Keresés a lemezek között</h1>

        <p>
            <?php foreach ($mufajok as $nev => $db): ?>
                <span class="badge <?= $nev === $mufaj ? "text-bg-dark" : "text-bg-light" ?>"><?= e($nev) ?> (<?= $db ?>)</span>
            <?php endforeach ?>
        </p>

        <?php if (!$talalatok): ?>
            <div class="alert alert-info">Nincs a feltételeknek megfelelő lemez.</div>
        <?php else: ?>
            <p class="text-body-secondary"><?= count($talalatok) ?> találat a <?= count($lemezek) ?> lemezből, átlagosan <?= arFt($atlag) ?></p>
            <table class="table bg-white">
                <thead>
                    <tr><th>#</th><th>Lemez</th><th>Műfaj</th><th>Év</th><th class="text-end">Ár</th></tr>
                </thead>
                <tbody>
                    <?php foreach ($talalatok as $i => $lemez): ?>
                        <tr>
                            <td><?= $i + 1 ?></td>
                            <td><b><?= e($lemez["cim"]) ?></b><br><small><?= e($lemez["eloado"]) ?></small></td>
                            <td><?= e(implode(", ", $lemez["mufajok"])) ?></td>
                            <td><?= $lemez["ev"] ?></td>
                            <td class="text-end"><?= arFt($lemez["ar"]) ?></td>
                        </tr>
                    <?php endforeach ?>
                </tbody>
            </table>
        <?php endif ?>
    </div>
</body>
</html>
