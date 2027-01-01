<?php
require_once "functions.php";

const FEJLESZTES = true;            // éles oldalon: false

$hibak = [];
$rendelesek = [];
try {
    foreach (betolt("rendelesek.json") as $i => $r) {
        $baj = ellenoriz($r);
        if ($baj === null) {
            $rendelesek[] = $r;
        } else {
            $hibak[] = ($i + 1) . ". rendelés: $baj";
        }
    }
} catch (Exception $e) {
    $hibak[] = $e->getMessage();
}

foreach ($hibak as $hiba) {
    error_log($hiba);               // a naplóba mindig bekerül
}
$osszesen = array_sum(array_map(fn($r) => $r["ar"] * $r["db"], $rendelesek));
?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Rendelések</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <div class="container py-4">
        <h1 class="h3">Rendelések</h1>

        <?php if ($hibak && FEJLESZTES): ?>
            <div class="alert alert-warning">
                <b>Fejlesztői üzenet:</b>
                <ul class="mb-0">
                    <?php foreach ($hibak as $hiba): ?>
                        <li><?= e($hiba) ?></li>
                    <?php endforeach ?>
                </ul>
            </div>
        <?php endif ?>

        <?php if (!$rendelesek): ?>
            <p>Jelenleg nincs megjeleníthető rendelés.</p>
        <?php else: ?>
            <table class="table bg-white">
                <thead>
                    <tr><th>Vevő</th><th>Lemez</th><th class="text-end">Darab</th><th class="text-end">Fizetendő</th></tr>
                </thead>
                <tbody>
                    <?php foreach ($rendelesek as $r): ?>
                        <tr>
                            <td><?= e($r["vevo"]) ?></td>
                            <td><?= e($r["lemez"]) ?></td>
                            <td class="text-end"><?= $r["db"] ?></td>
                            <td class="text-end"><?= arFt($r["ar"] * $r["db"]) ?></td>
                        </tr>
                    <?php endforeach ?>
                </tbody>
                <tfoot>
                    <tr><th colspan="3">Összesen</th><th class="text-end"><?= arFt($osszesen) ?></th></tr>
                </tfoot>
            </table>
        <?php endif ?>
    </div>
</body>
</html>
