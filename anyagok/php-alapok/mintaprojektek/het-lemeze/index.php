<?php
// ---------- Adatok ----------
$cim = "Éjjeli járat";
$eloado = "Holdfény Expressz";
$ar = 5990;
$akcio = 20;                        // százalék, 0: nincs akció
$keszlet = 3;
$ertekeles = 4.3;
$mufajok = ["rock", "blues"];
$dalok = ["Peronfény", "Váltó", "Éjfél", "Alagút", "Utolsó megálló"];

// ---------- Számolás, döntések ----------
$fizetendo = $ar * (100 - $akcio) / 100;
$vanKeszlet = $keszlet > 0;
$teli = (int) round($ertekeles);
$csillagok = str_repeat("★", $teli) . str_repeat("☆", 5 - $teli);

[$jelveny, $felirat] = match (true) {
    $keszlet === 0 => ["bg-secondary", "Elfogyott"],
    $keszlet <= 3 => ["bg-warning text-dark", "Utolsó darabok"],
    default => ["bg-success", "Raktáron"],
};

$regiAr = number_format($ar, 0, ",", " ");
$ujAr = number_format($fizetendo, 0, ",", " ");
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>A hét lemeze: <?= $cim ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="h4 text-body-secondary">A hét lemeze</h1>
        <div class="card shadow-sm">
            <div class="card-body">
                <span class="badge <?= $jelveny ?>"><?= $felirat ?></span>
                <h2 class="mt-2 mb-0"><?= $cim ?></h2>
                <p class="text-body-secondary"><?= $eloado ?> · <span class="text-warning"><?= $csillagok ?></span></p>

                <?php foreach ($mufajok as $mufaj): ?>
                    <span class="badge text-bg-light border"><?= $mufaj ?></span>
                <?php endforeach ?>

                <ol class="mt-3">
                    <?php foreach ($dalok as $dal): ?>
                        <li><?= $dal ?></li>
                    <?php endforeach ?>
                </ol>

                <?php if ($akcio > 0): ?>
                    <p><s><?= $regiAr ?> Ft</s> <b class="text-danger fs-4"><?= $ujAr ?> Ft</b></p>
                <?php else: ?>
                    <p><b class="fs-4"><?= $regiAr ?> Ft</b></p>
                <?php endif ?>

                <button class="btn btn-primary" <?= $vanKeszlet ? "" : "disabled" ?>>Kosárba</button>
            </div>
        </div>
    </div>
</body>
</html>
