<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");
$uj = szoveg($_GET, "uj");

$oldalcim = "Lemezek";
require "fejlec.php";
?>

<?php if ($uj !== ""): ?>
    <div class="alert alert-success">„<?= e($uj) ?>”: minden adat rendben van. (A mentés a 13. részben készül el.)</div>
<?php endif ?>

<p><a class="btn btn-dark" href="uj.php">+ Új lemez</a></p>
<ul class="list-group">
    <?php foreach ($lemezek as $lemez): ?>
        <li class="list-group-item"><b><?= e($lemez["cim"]) ?></b>, <?= e($lemez["eloado"]) ?> (<?= $lemez["ev"] ?>)</li>
    <?php endforeach ?>
</ul>

<?php require "lablec.php" ?>
