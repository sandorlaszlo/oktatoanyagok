<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");

$oldalcim = "Lemezek";
require "fejlec.php";
?>

<div class="row row-cols-1 row-cols-sm-2 g-3">
    <?php foreach ($lemezek as $l): ?>
        <?php $maradt = $l["keszlet"] - kosarban($l["id"]) ?>
        <div class="col">
            <div class="card h-100">
                <div class="card-body">
                    <h2 class="h5"><?= e($l["cim"]) ?></h2>
                    <p class="text-body-secondary mb-2"><?= e($l["eloado"]) ?></p>
                    <form method="post" action="kosar.php" class="d-flex justify-content-between align-items-center">
                        <input type="hidden" name="muvelet" value="plusz">
                        <b><?= arFt($l["ar"]) ?></b>
                        <button class="btn btn-dark btn-sm" name="id" value="<?= $l["id"] ?>" <?= $maradt < 1 ? "disabled" : "" ?>>
                            <?= $maradt < 1 ? "Elfogyott" : "Kosárba" ?>
                        </button>
                    </form>
                </div>
            </div>
        </div>
    <?php endforeach ?>
</div>

<?php require "lablec.php" ?>
