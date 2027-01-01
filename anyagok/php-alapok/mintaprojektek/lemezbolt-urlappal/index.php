<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");
$mufajok = mufajSzamok($lemezek);                   // még a teljes listából!
$rendezesek = ["cim" => "cím szerint", "ar" => "legolcsóbb elöl", "uj" => "legújabb elöl"];
const MERET = 4;

// ---------- Beérkező értékek ----------
$q = szoveg($_GET, "q");
$mufaj = szoveg($_GET, "mufaj");
$maxAr = egesz($_GET, "max");
$raktaron = isset($_GET["raktaron"]);
$rend = szoveg($_GET, "rend");
if (!isset($mufajok[$mufaj])) $mufaj = "";
if (!isset($rendezesek[$rend])) $rend = "cim";

// ---------- A lista előállítása ----------
$talalatok = rendez(szur($lemezek, $q, $mufaj, $maxAr, $raktaron), $rend);
$oldalak = max(1, (int) ceil(count($talalatok) / MERET));
$oldal = max(1, min(egesz($_GET, "oldal") ?? 1, $oldalak));
$lathato = array_slice($talalatok, ($oldal - 1) * MERET, MERET);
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
        <h1 class="h3 mb-3">Keresés a lemezek között</h1>

        <form class="row g-2 mb-3">
            <input type="hidden" name="mufaj" value="<?= e($mufaj) ?>">
            <div class="col-sm-4">
                <input class="form-control" type="search" name="q" placeholder="cím vagy előadó" value="<?= e($q) ?>">
            </div>
            <div class="col-sm-3">
                <input class="form-control" type="number" name="max" min="0" placeholder="legfeljebb (Ft)" value="<?= $maxAr ?>">
            </div>
            <div class="col-sm-3">
                <select class="form-select" name="rend">
                    <?php foreach ($rendezesek as $kod => $felirat): ?>
                        <option value="<?= $kod ?>" <?= $kod === $rend ? "selected" : "" ?>><?= $felirat ?></option>
                    <?php endforeach ?>
                </select>
            </div>
            <div class="col-sm-2">
                <button class="btn btn-dark w-100">Keresés</button>
            </div>
            <div class="col-12">
                <label><input type="checkbox" name="raktaron" <?= $raktaron ? "checked" : "" ?>> csak ami raktáron van</label>
            </div>
        </form>

        <p>
            <a class="badge text-decoration-none <?= $mufaj === "" ? "text-bg-dark" : "text-bg-light border" ?>" href="<?= e(lapcim(["mufaj" => null, "oldal" => null])) ?>">mind</a>
            <?php foreach ($mufajok as $nev => $db): ?>
                <a class="badge text-decoration-none <?= $nev === $mufaj ? "text-bg-dark" : "text-bg-light border" ?>" href="<?= e(lapcim(["mufaj" => $nev, "oldal" => null])) ?>"><?= e($nev) ?> (<?= $db ?>)</a>
            <?php endforeach ?>
        </p>

        <?php if (!$talalatok): ?>
            <div class="alert alert-info">Nincs a feltételeknek megfelelő lemez. <a href="index.php">Minden lemez</a></div>
        <?php else: ?>
            <p class="text-body-secondary"><?= count($talalatok) ?> találat</p>
            <table class="table bg-white">
                <?php foreach ($lathato as $lemez): ?>
                    <tr>
                        <td><b><?= e($lemez["cim"]) ?></b><br><small><?= e($lemez["eloado"]) ?>, <?= $lemez["ev"] ?></small></td>
                        <td><?= e(implode(", ", $lemez["mufajok"])) ?></td>
                        <td class="text-end"><?= arFt($lemez["ar"]) ?></td>
                    </tr>
                <?php endforeach ?>
            </table>
            <?php if ($oldalak > 1): ?>
                <ul class="pagination">
                    <?php for ($i = 1; $i <= $oldalak; $i++): ?>
                        <li class="page-item <?= $i === $oldal ? "active" : "" ?>"><a class="page-link" href="<?= e(lapcim(["oldal" => $i])) ?>"><?= $i ?></a></li>
                    <?php endfor ?>
                </ul>
            <?php endif ?>
        <?php endif ?>
    </div>
</body>
</html>
