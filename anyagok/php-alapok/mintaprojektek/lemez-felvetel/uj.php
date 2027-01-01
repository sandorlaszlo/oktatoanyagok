<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");

$adat = URES_LEMEZ;
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat = lemezUrlapbol($_POST);
    $hibak = ellenoriz($adat, $lemezek);

    if (!$hibak) {
        // 13. rész: itt kerül be a lemez a JSON-fájlba
        header("Location: index.php?" . http_build_query(["uj" => $adat["cim"]]));
        exit;
    }
}

$oldalcim = "Új lemez";
require "fejlec.php";
?>

<h1 class="h3">Új lemez</h1>
<?php if ($hibak): ?>
    <div class="alert alert-danger"><?= count($hibak) ?> mezőt javítani kell.</div>
<?php endif ?>

<form method="post" novalidate class="row g-3">
    <div class="col-sm-6">
        <label class="form-label" for="cim">Cím</label>
        <input class="form-control<?= hibaOsztaly($hibak, "cim") ?>" id="cim" name="cim" value="<?= e($adat["cim"]) ?>">
        <?= hibaUzenet($hibak, "cim") ?>
    </div>
    <div class="col-sm-6">
        <label class="form-label" for="eloado">Előadó</label>
        <input class="form-control<?= hibaOsztaly($hibak, "eloado") ?>" id="eloado" name="eloado" value="<?= e($adat["eloado"]) ?>">
        <?= hibaUzenet($hibak, "eloado") ?>
    </div>
    <div class="col-sm-6">
        <label class="form-label" for="ev">Kiadás éve</label>
        <input class="form-control<?= hibaOsztaly($hibak, "ev") ?>" id="ev" name="ev" type="number" value="<?= e($adat["ev"]) ?>">
        <?= hibaUzenet($hibak, "ev") ?>
    </div>
    <div class="col-sm-6">
        <label class="form-label" for="ar">Ár (Ft)</label>
        <input class="form-control<?= hibaOsztaly($hibak, "ar") ?>" id="ar" name="ar" type="number" value="<?= e($adat["ar"]) ?>">
        <?= hibaUzenet($hibak, "ar") ?>
    </div>
    <div class="col-12">
        <div class="<?= hibaOsztaly($hibak, "mufajok") ?>">
            <?php foreach (MUFAJOK as $m): ?>
                <label class="me-3"><input type="checkbox" name="mufajok[]" value="<?= $m ?>" <?= in_array($m, $adat["mufajok"]) ? "checked" : "" ?>> <?= $m ?></label>
            <?php endforeach ?>
        </div>
        <?= hibaUzenet($hibak, "mufajok") ?>
    </div>
    <div class="col-12">
        <label class="form-label" for="leiras">Leírás (elhagyható)</label>
        <textarea class="form-control<?= hibaOsztaly($hibak, "leiras") ?>" id="leiras" name="leiras" rows="3"><?= e($adat["leiras"]) ?></textarea>
        <?= hibaUzenet($hibak, "leiras") ?>
    </div>
    <div class="col-12">
        <button class="btn btn-dark">Felvétel</button>
        <a class="btn btn-outline-secondary" href="index.php">Mégse</a>
    </div>
</form>

<?php require "lablec.php" ?>
