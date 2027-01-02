<?php
require_once "LemezTar.php";
require_once "functions.php";

$tar = new LemezTar("lemezek.json");
$lemez = $tar->keres(egesz($_GET, "id"));
if ($lemez === null) {
    require "404.php";
    exit;
}

$oldalcim = $lemez->cim;
require "fejlec.php";
?>

<p><a href="index.php">← Minden lemez</a></p>
<h1 class="h3"><?= e($lemez->cim) ?></h1>
<p class="text-body-secondary"><?= e($lemez->eloado) ?>, <?= $lemez->ev ?>, <?= e($lemez->mufaj) ?></p>
<p class="h5"><?= $lemez->arFt() ?></p>
<p><?= $lemez->kaphato() ? "Készleten: $lemez->keszlet db" : "Jelenleg nem kapható." ?></p>

<?php $tobbi = $tar->hasonlok($lemez) ?>
<?php if ($tobbi): ?>
    <h2 class="h5">Hasonló lemezek</h2>
    <ul>
        <?php foreach ($tobbi as $h): ?>
            <li><a href="reszletek.php?id=<?= $h->id ?>"><?= e($h->cim) ?></a></li>
        <?php endforeach ?>
    </ul>
<?php endif ?>

<?php require "lablec.php" ?>
