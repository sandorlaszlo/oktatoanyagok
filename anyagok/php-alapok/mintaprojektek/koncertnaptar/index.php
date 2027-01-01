<?php
require_once "functions.php";

$ma = "2027-03-10";                    // élesben: date("Y-m-d")
$koncertek = betolt("koncertek.json");

$varosok = array_unique(array_column($koncertek, "varos"));
usort($varosok, fn($a, $b) => abc($a) <=> abc($b));

$jovobeli = array_filter($koncertek, fn($k) => $k["datum"] >= $ma);
usort($jovobeli, fn($a, $b) => [$a["datum"], $a["kezdes"]] <=> [$b["datum"], $b["kezdes"]]);

$honapok = [];
foreach ($jovobeli as $koncert) {
    $honapok[honap($koncert["datum"])][] = $koncert;
}
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Koncertnaptár</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="h3">Koncertnaptár</h1>
        <p class="text-body-secondary">Városok: <?= e(implode(", ", $varosok)) ?></p>

        <?php if (!$honapok): ?>
            <div class="alert alert-info">Nincs meghirdetett koncert.</div>
        <?php endif ?>

        <?php foreach ($honapok as $honap => $lista): ?>
            <h2 class="h5 mt-4"><?= $honap ?></h2>
            <ul class="list-group">
                <?php foreach ($lista as $k): ?>
                    <li class="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                            <b><?= e($k["eloado"]) ?></b> – <?= e($k["varos"]) ?><br>
                            <small><?= magyarDatum($k["datum"]) ?>, <?= e($k["kezdes"]) ?></small>
                        </div>
                        <?php $nap = napokSzama($ma, $k["datum"]); ?>
                        <span class="badge <?= $nap <= 7 ? "text-bg-danger" : "text-bg-secondary" ?>"><?= $nap === 0 ? "ma!" : "$nap nap múlva" ?></span>
                    </li>
                <?php endforeach ?>
            </ul>
        <?php endforeach ?>
    </div>
</body>
</html>
