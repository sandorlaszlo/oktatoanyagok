<?php
// ---------- Adatok ----------
$lemezek = [
    ["cim" => "Éjjeli járat", "eloado" => "Holdfény Expressz", "ar" => 5990, "keszlet" => 3, "mufajok" => ["rock", "blues"]],
    ["cim" => "Hajnali köd", "eloado" => "Kovács Trió", "ar" => 4490, "keszlet" => 8, "mufajok" => ["jazz"]],
    ["cim" => "Forgószél", "eloado" => "Szélmalom", "ar" => 6990, "keszlet" => 0, "mufajok" => ["pop", "rock"]],
    ["cim" => "Kék óra", "eloado" => "Holdfény Expressz", "ar" => 5490, "keszlet" => 5, "mufajok" => ["blues"]],
];

// ---------- Összesítés ----------
$darab = 0;
$ertek = 0;
$mufajok = [];
$elfogyott = [];
foreach ($lemezek as $lemez) {
    $darab += $lemez["keszlet"];
    $ertek += $lemez["keszlet"] * $lemez["ar"];
    foreach ($lemez["mufajok"] as $mufaj) {
        $mufajok[$mufaj] = ($mufajok[$mufaj] ?? 0) + 1;
    }
    if ($lemez["keszlet"] === 0) {
        $elfogyott[] = $lemez["cim"];
    }
}
arsort($mufajok);
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Leltár</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="h3">Leltár</h1>
        <p>
            <?php foreach ($mufajok as $mufaj => $db): ?>
                <span class="badge text-bg-dark"><?= $mufaj ?> <span class="badge text-bg-light"><?= $db ?></span></span>
            <?php endforeach ?>
        </p>

        <?php if ($elfogyott): ?>
            <div class="alert alert-warning">Rendelni kell: <?= implode(", ", $elfogyott) ?></div>
        <?php endif ?>

        <table class="table bg-white">
            <thead>
                <tr><th>#</th><th>Lemez</th><th>Műfaj</th><th class="text-end">Ár</th><th class="text-end">Készlet</th></tr>
            </thead>
            <tbody>
                <?php foreach ($lemezek as $i => $lemez): ?>
                    <tr class="<?= $lemez["keszlet"] === 0 ? "table-warning" : "" ?>">
                        <td><?= $i + 1 ?></td>
                        <td><b><?= $lemez["cim"] ?></b><br><small><?= $lemez["eloado"] ?></small></td>
                        <td><?= implode(", ", $lemez["mufajok"]) ?></td>
                        <td class="text-end"><?= number_format($lemez["ar"], 0, ",", " ") ?> Ft</td>
                        <td class="text-end"><?= $lemez["keszlet"] ?></td>
                    </tr>
                <?php endforeach ?>
            </tbody>
            <tfoot>
                <tr><th colspan="3">Leltári érték és darabszám</th><th class="text-end"><?= number_format($ertek, 0, ",", " ") ?> Ft</th><th class="text-end"><?= $darab ?></th></tr>
            </tfoot>
        </table>
    </div>
</body>
</html>
