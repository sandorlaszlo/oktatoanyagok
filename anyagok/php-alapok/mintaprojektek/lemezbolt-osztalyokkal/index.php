<?php
require_once "LemezTar.php";
require_once "functions.php";

$tar = new LemezTar("lemezek.json");
$q = szoveg($_GET, "q");
$mufaj = szoveg($_GET, "mufaj");
$talalatok = $tar->szurt($q, $mufaj);

$oldalcim = "Lemezek";
require "fejlec.php";
?>

<form class="row g-2 mb-3">
    <div class="col-sm-6"><input class="form-control" type="search" name="q" placeholder="cím vagy előadó" value="<?= e($q) ?>"></div>
    <div class="col-sm-4">
        <select class="form-select" name="mufaj">
            <option value="">minden műfaj</option>
            <?php foreach ($tar->mufajok() as $m): ?>
                <option <?= $m === $mufaj ? "selected" : "" ?>><?= e($m) ?></option>
            <?php endforeach ?>
        </select>
    </div>
    <div class="col-sm-2"><button class="btn btn-dark w-100">Keresés</button></div>
</form>

<?php if (!$talalatok): ?>
    <div class="alert alert-info">Nincs a feltételeknek megfelelő lemez.</div>
<?php endif ?>
<div class="list-group">
    <?php foreach ($talalatok as $lemez): ?>
        <a class="list-group-item list-group-item-action d-flex justify-content-between" href="reszletek.php?id=<?= $lemez->id ?>">
            <span><b><?= e($lemez->cim) ?></b><br><small><?= e($lemez->eloado) ?></small></span>
            <span class="text-end"><?= $lemez->arFt() ?><br><small><?= $lemez->kaphato() ? "raktáron" : "elfogyott" ?></small></span>
        </a>
    <?php endforeach ?>
</div>

<?php require "lablec.php" ?>
