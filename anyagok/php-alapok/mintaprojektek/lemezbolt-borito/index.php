<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");

$oldalcim = "Lemezek";
require "fejlec.php";
?>

<div class="d-flex justify-content-between align-items-center mb-3">
    <h1 class="h3 mb-0">Lemezek</h1>
    <a class="btn btn-dark" href="szerkesztes.php">+ Új lemez</a>
</div>
<div class="row row-cols-2 row-cols-md-4 g-3">
    <?php foreach ($lemezek as $l): ?>
        <div class="col">
            <div class="card h-100">
                <img class="card-img-top" src="<?= e(boritoUrl($l)) ?>" alt="<?= e($l["cim"]) ?> borítója" style="aspect-ratio: 1; object-fit: cover">
                <div class="card-body">
                    <h2 class="h6"><?= e($l["cim"]) ?></h2>
                    <p class="mb-2"><?= arFt($l["ar"]) ?></p>
                    <a class="btn btn-sm btn-outline-dark" href="szerkesztes.php?id=<?= $l["id"] ?>">Szerkesztés</a>
                </div>
            </div>
        </div>
    <?php endforeach ?>
</div>

<?php require "lablec.php" ?>
