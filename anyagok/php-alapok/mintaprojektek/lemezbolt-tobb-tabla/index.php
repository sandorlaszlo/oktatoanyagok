<?php
require_once "indul.php";
$mufajId = egesz($_GET, "mufaj");
$lemezek = $lemezTar->mind($mufajId, $en["id"] ?? null);

$oldalcim = "Lemezek";
require "fejlec.php";
?>

<div class="d-flex justify-content-between align-items-center mb-3">
    <h1 class="h3 mb-0">Lemezek</h1>
    <?php if (admin()): ?>
        <a class="btn btn-dark" href="lemez.php">+ Új lemez</a>
    <?php endif ?>
</div>
<p>
    <a class="badge <?= $mufajId ? "text-bg-light border" : "text-bg-dark" ?> text-decoration-none" href="index.php">mind</a>
    <?php foreach ($lemezTar->mufajok() as $m): ?>
        <a class="badge <?= $m["id"] == $mufajId ? "text-bg-dark" : "text-bg-light border" ?> text-decoration-none" href="index.php?mufaj=<?= $m["id"] ?>"><?= e($m["nev"]) ?></a>
    <?php endforeach ?>
</p>

<?php if (!$lemezek): ?>
    <div class="alert alert-info">Ebben a műfajban még nincs lemezünk.</div>
<?php endif ?>
<table class="table bg-white align-middle">
    <?php foreach ($lemezek as $l): ?>
        <tr>
            <td><b><?= e($l["cim"]) ?></b><br><small><?= e($l["eloado"]) ?>, <?= $l["ev"] ?></small></td>
            <td><small><?= e($l["mufajok"]) ?></small></td>
            <td class="text-end"><?= arFt($l["ar"]) ?></td>
            <td class="text-end">
                <?php if ($en): ?>
                    <form method="post" action="kivansag.php" class="d-inline"><button class="btn btn-sm btn-outline-danger" name="lemez" value="<?= $l["id"] ?>"><?= $l["kedvenc"] ? "♥" : "♡" ?></button></form>
                <?php endif ?>
                <?php if (admin()): ?>
                    <a class="btn btn-sm btn-outline-dark" href="lemez.php?id=<?= $l["id"] ?>">Szerkesztés</a>
                <?php endif ?>
            </td>
        </tr>
    <?php endforeach ?>
</table>

<?php require "lablec.php" ?>
