<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");
$uzenet = UZENETEK[szoveg($_GET, "kesz")] ?? "";

$oldalcim = "Készlet";
require "fejlec.php";
?>

<?php if ($uzenet !== ""): ?>
    <div class="alert alert-success"><?= $uzenet ?></div>
<?php endif ?>

<div class="d-flex justify-content-between align-items-center mb-3">
    <h1 class="h3 mb-0">Készlet</h1>
    <a class="btn btn-dark" href="uj.php">+ Új lemez</a>
</div>

<?php if (!$lemezek): ?>
    <div class="alert alert-info">Még nincs egyetlen lemez sem.</div>
<?php endif ?>
<table class="table bg-white align-middle">
    <?php foreach ($lemezek as $l): ?>
        <tr>
            <td><b><?= e($l["cim"]) ?></b><br><small><?= e($l["eloado"]) ?>, <?= $l["ev"] ?></small></td>
            <td><?= e(implode(", ", $l["mufajok"])) ?></td>
            <td class="text-end"><?= arFt($l["ar"]) ?></td>
            <td class="text-end">
                <a class="btn btn-sm btn-outline-dark" href="szerkesztes.php?id=<?= $l["id"] ?>">Szerkesztés</a>
                <a class="btn btn-sm btn-outline-danger" href="torles.php?id=<?= $l["id"] ?>">Törlés</a>
            </td>
        </tr>
    <?php endforeach ?>
</table>

<?php require "lablec.php" ?>
