<?php
require_once "functions.php";

// Az id nélküli cím új lemezt jelent
$lemezek = betolt("lemezek.json");
$uj = !isset($_GET["id"]);
$lemez = $uj ? ["id" => kovetkezoId($lemezek), "cim" => "", "ar" => "", "borito" => null] : keresId($lemezek, egesz($_GET, "id"));
if ($lemez === null) {
    http_response_code(404);
    exit("Nincs ilyen lemez.");
}
$adat = ["cim" => $lemez["cim"], "ar" => (string) $lemez["ar"]];
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat = ["cim" => szoveg($_POST, "cim"), "ar" => szoveg($_POST, "ar")];
    $ar = egesz($_POST, "ar");
    $kep = $_FILES["borito"] ?? [];
    $vanKep = ($kep["error"] ?? UPLOAD_ERR_NO_FILE) !== UPLOAD_ERR_NO_FILE;

    if ($adat["cim"] === "") $hibak["cim"] = "A cím kötelező.";
    if ($ar === null || $ar < 500 || $ar > 50000) $hibak["ar"] = "500 és 50 000 közötti egész számot írj!";
    if ($vanKep && kepHiba($kep) !== "") $hibak["borito"] = kepHiba($kep);       // a borító nem kötelező

    if (!$hibak) {
        $regi = $lemez["borito"];
        $borito = $regi;
        if ($vanKep) $borito = kepMentes($kep, BORITOK);                          // 1. az új kép a mappába
        elseif (isset($_POST["levesz"])) $borito = null;

        $kesz = ["id" => $lemez["id"], "cim" => $adat["cim"], "ar" => $ar, "borito" => $borito];
        ment("lemezek.json", $uj ? [...$lemezek, $kesz] : cserelId($lemezek, $lemez["id"], $kesz));      // 2. az adat

        if ($regi !== null && $regi !== $borito) kepTorles($regi, BORITOK);       // 3. a régi kép törlése
        header("Location: index.php");
        exit;
    }
}

$oldalcim = $uj ? "Új lemez" : "Szerkesztés";
require "fejlec.php";
?>

<h1 class="h3"><?= $oldalcim ?></h1>
<form method="post" enctype="multipart/form-data" novalidate class="row g-4">
    <div class="col-md-4">
        <img class="img-fluid rounded" src="<?= e(boritoUrl($lemez)) ?>" alt="A mostani borító">
    </div>
    <div class="col-md-8">
        <?php foreach (["cim" => "Cím", "ar" => "Ár (Ft)"] as $mezo => $felirat): ?>
            <div class="mb-3">
                <label class="form-label" for="<?= $mezo ?>"><?= $felirat ?></label>
                <input class="form-control<?= hibaOsztaly($hibak, $mezo) ?>" id="<?= $mezo ?>" name="<?= $mezo ?>" value="<?= e($adat[$mezo]) ?>">
                <?= hibaUzenet($hibak, $mezo) ?>
            </div>
        <?php endforeach ?>
        <div class="mb-3">
            <label class="form-label" for="borito">Borító (PNG, JPG vagy WebP, legfeljebb 2 MB)</label>
            <input class="form-control<?= hibaOsztaly($hibak, "borito") ?>" type="file" id="borito" name="borito" accept="image/png,image/jpeg,image/webp">
            <?= hibaUzenet($hibak, "borito") ?>
        </div>
        <?php if ($lemez["borito"] !== null): ?>
            <p><label><input type="checkbox" name="levesz"> a mostani borító levétele</label></p>
        <?php endif ?>
        <button class="btn btn-dark">Mentés</button>
        <a class="btn btn-outline-secondary" href="index.php">Mégse</a>
    </div>
</form>

<?php require "lablec.php" ?>
