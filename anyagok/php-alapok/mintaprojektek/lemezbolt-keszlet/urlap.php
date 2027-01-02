<?php /* Az uj.php és a szerkesztes.php közös űrlapja. Ezeket kapja: $oldalcim, $adat, $hibak */ ?>

<h1 class="h3"><?= e($oldalcim) ?></h1>
<form method="post" novalidate class="row g-3">
    <?php foreach (["cim" => "Cím", "eloado" => "Előadó", "ev" => "Kiadás éve", "ar" => "Ár (Ft)"] as $mezo => $felirat): ?>
        <div class="col-sm-6">
            <label class="form-label" for="<?= $mezo ?>"><?= $felirat ?></label>
            <input class="form-control<?= hibaOsztaly($hibak, $mezo) ?>" id="<?= $mezo ?>" name="<?= $mezo ?>" value="<?= e($adat[$mezo]) ?>">
            <?= hibaUzenet($hibak, $mezo) ?>
        </div>
    <?php endforeach ?>
    <div class="col-12">
        <div class="<?= hibaOsztaly($hibak, "mufajok") ?>">
            <?php foreach (MUFAJOK as $m): ?>
                <label class="me-3"><input type="checkbox" name="mufajok[]" value="<?= $m ?>" <?= in_array($m, $adat["mufajok"]) ? "checked" : "" ?>> <?= $m ?></label>
            <?php endforeach ?>
        </div>
        <?= hibaUzenet($hibak, "mufajok") ?>
    </div>
    <div class="col-12">
        <button class="btn btn-dark">Mentés</button>
        <a class="btn btn-outline-secondary" href="index.php">Mégse</a>
    </div>
</form>
