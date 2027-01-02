<?php
require_once "indul.php";
$lemezek = $tar->mind();

$oldalcim = "Készlet";
require "fejlec.php";
?>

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
            <td><b><?= e($l->cim) ?></b><br><small><?= e($l->eloado) ?>, <?= $l->ev ?></small></td>
            <td><?= e($l->mufaj) ?></td>
            <td class="text-end"><?= $l->arFt() ?><br><small><?= $l->kaphato() ? "$l->keszlet db" : "elfogyott" ?></small></td>
            <td class="text-end">
                <a class="btn btn-sm btn-outline-dark" href="szerkesztes.php?id=<?= $l->id ?>">Szerkesztés</a>
                <a class="btn btn-sm btn-outline-danger" href="torles.php?id=<?= $l->id ?>">Törlés</a>
            </td>
        </tr>
    <?php endforeach ?>
</table>

<?php require "lablec.php" ?>
