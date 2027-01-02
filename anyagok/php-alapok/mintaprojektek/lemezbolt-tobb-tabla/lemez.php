<?php
// Új lemez (id nélkül) és szerkesztés (id-vel), csak adminnak
require_once "indul.php";
kellAdmin();

$id = isset($_GET["id"]) ? egesz($_GET, "id") ?? 0 : null;
$adat = $id === null ? URES_LEMEZ : $lemezTar->keres($id);
if ($adat === null) hibaOldal(404, "Nincs ilyen lemez.");
$eloadok = $lemezTar->eloadok();
$mufajok = $lemezTar->mufajok();
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    if (isset($_POST["torol"]) && $id !== null) {
        $lemezTar->torol($id);
        uzen("A lemezt töröltük: {$adat["cim"]}");
        header("Location: index.php");
        exit;
    }
    $adat = lemezUrlapbol($_POST);
    $hibak = ellenoriz($adat, array_column($eloadok, "id"), array_column($mufajok, "id"));
    if (!$hibak) {
        $lemezTar->ment($id, $adat);
        uzen("Elmentve: {$adat["cim"]}");
        header("Location: index.php");
        exit;
    }
}

$oldalcim = $id === null ? "Új lemez" : "Szerkesztés";
require "fejlec.php";
?>

<h1 class="h3"><?= $oldalcim ?></h1>
<form method="post" novalidate class="row g-3">
    <?php foreach (["cim" => "Cím", "ev" => "Kiadás éve", "ar" => "Ár (Ft)", "keszlet" => "Készlet (db)"] as $mezo => $felirat): ?>
        <div class="col-sm-6"><?= mezo($felirat, $mezo, "text", $adat, $hibak) ?></div>
    <?php endforeach ?>
    <div class="col-sm-6">
        <label class="form-label" for="eloado_id">Előadó</label>
        <select class="form-select<?= isset($hibak["eloado_id"]) ? " is-invalid" : "" ?>" id="eloado_id" name="eloado_id">
            <option value="">válassz…</option>
            <?php foreach ($eloadok as $e): ?>
                <option value="<?= $e["id"] ?>" <?= $e["id"] == $adat["eloado_id"] ? "selected" : "" ?>><?= e($e["nev"]) ?></option>
            <?php endforeach ?>
        </select>
        <div class="invalid-feedback"><?= $hibak["eloado_id"] ?? "" ?></div>
    </div>
    <div class="col-12">
        <?php foreach ($mufajok as $m): ?>
            <label class="me-3"><input type="checkbox" name="mufajok[]" value="<?= $m["id"] ?>" <?= in_array($m["id"], $adat["mufajok"]) ? "checked" : "" ?>> <?= e($m["nev"]) ?></label>
        <?php endforeach ?>
        <div class="text-danger small"><?= $hibak["mufajok"] ?? "" ?></div>
    </div>
    <div class="col-12">
        <button class="btn btn-dark">Mentés</button>
        <a class="btn btn-outline-secondary" href="index.php">Mégse</a>
        <?php if ($id !== null): ?>
            <button class="btn btn-outline-danger float-end" name="torol" value="1">Törlés</button>
        <?php endif ?>
    </div>
</form>

<?php require "lablec.php" ?>
