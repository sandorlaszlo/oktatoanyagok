<?php
// Nyers adatok
$cim = "Éjjeli járat";
$eloado = "Holdfény Expressz";
$megjelent = "2024-10-18";
$mufajok = "rock,blues";
$hossz = 2527;                  // másodperc
$dalok = 11;
$ar = 12990;
$keszlet = null;                // még nem tudjuk
$leiras = "Tizenegy dal egy éjszakai vonatútról. A felvétel egyetlen hétvége alatt készült, egy régi váróteremben.";

const AFA = 27;

// Előkészítés a megjelenítéshez
$monogram = mb_substr($eloado, 0, 1) . mb_substr($cim, 0, 1);
$ev = explode("-", $megjelent)[0];
$mufajLista = implode(" · ", explode(",", $mufajok));
$ido = sprintf("%d:%02d", intdiv($hossz, 60), $hossz % 60);
$netto = number_format($ar / (100 + AFA) * 100, 0, ",", " ");
$brutto = number_format($ar, 0, ",", " ");
$rovid = mb_substr($leiras, 0, 60) . "…";
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= "$cim – $eloado" ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <div class="card shadow-sm">
            <div class="card-body d-flex gap-4">
                <div class="bg-dark text-white rounded fs-1 fw-bold d-flex align-items-center justify-content-center flex-shrink-0" style="width: 120px; height: 120px;"><?= $monogram ?></div>
                <div>
                    <h1 class="h3 mb-1"><?= $cim ?></h1>
                    <p class="text-body-secondary mb-2"><?= $eloado ?>, <?= $ev ?></p>
                    <p class="mb-2"><?= $rovid ?></p>
                    <ul class="mb-3">
                        <li>Műfaj: <?= $mufajLista ?></li>
                        <li><?= $dalok ?> dal, <?= $ido ?></li>
                        <li>Készlet: <?= $keszlet ?? "érdeklődj az üzletben" ?></li>
                    </ul>
                    <p class="mb-0"><b class="fs-4"><?= $brutto ?> Ft</b> <small class="text-body-secondary">(nettó <?= $netto ?> Ft)</small></p>
                </div>
            </div>
        </div>
    </div>
</body>
</html>
