<?php /* Az uj.php és a szerkesztes.php közös űrlapja. Ezeket kapja: $oldalcim, $adat, $hibak */ ?>

<h1 class="h3"><?= e($oldalcim) ?></h1>
<form method="post" novalidate class="row g-3">
    <?php foreach (["cim" => "Cím", "eloado" => "Előadó", "ev" => "Kiadás éve", "ar" => "Ár (Ft)", "keszlet" => "Készlet (db)"] as $mezo => $felirat): ?>
        <div class="col-sm-6">
            <label class="form-label" for="<?= $mezo ?>"><?= $felirat ?></label>
            <input class="form-control<?= hibaOsztaly($hibak, $mezo) ?>" id="<?= $mezo ?>" name="<?= $mezo ?>" value="<?= e($adat[$mezo]) ?>">
            <?= hibaUzenet($hibak, $mezo) ?>
        </div>
    <?php endforeach ?>
    <div class="col-sm-6">
        <label class="form-label" for="mufaj">Műfaj</label>
        <select class="form-select<?= hibaOsztaly($hibak, "mufaj") ?>" id="mufaj" name="mufaj">
            <option value="">válassz…</option>
            <?php foreach (MUFAJOK as $m): ?>
                <option <?= $m === $adat["mufaj"] ? "selected" : "" ?>><?= $m ?></option>
            <?php endforeach ?>
        </select>
        <?= hibaUzenet($hibak, "mufaj") ?>
    </div>
    <div class="col-12">
        <button class="btn btn-dark">Mentés</button>
        <a class="btn btn-outline-secondary" href="index.php">Mégse</a>
    </div>
</form>
