<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");

$oldalcim = "Lemezek";
require "fejlec.php";
?>

<h1 class="h3">Lemezek</h1>
<table class="table bg-white align-middle">
    <?php foreach ($lemezek as $l): ?>
        <tr>
            <td><b><?= e($l["cim"]) ?></b><br><small><?= e($l["eloado"]) ?></small></td>
            <td class="text-end"><?= arFt($l["ar"]) ?></td>
            <?php if (admin()): ?>
                <td class="text-end"><a class="btn btn-sm btn-outline-dark" href="ar.php?id=<?= $l["id"] ?>">Ár átírása</a></td>
            <?php endif ?>
        </tr>
    <?php endforeach ?>
</table>
<?php if (!felhasznalo()): ?>
    <p>Törzsvásárlóknak 10% kedvezmény. <a href="regisztracio.php">Regisztrálj!</a></p>
<?php endif ?>

<?php require "lablec.php" ?>
