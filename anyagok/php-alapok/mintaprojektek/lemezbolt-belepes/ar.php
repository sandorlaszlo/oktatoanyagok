<?php
require_once "functions.php";
kellAdmin();

$lemezek = betolt("lemezek.json");
$lemez = keresId($lemezek, egesz($_GET, "id"));
if ($lemez === null) hibaOldal(404, "Nincs ilyen lemez.");
$adat = ["ar" => (string) $lemez["ar"]];
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat["ar"] = szoveg($_POST, "ar");
    $ar = egesz($_POST, "ar");
    if ($ar === null || $ar < 500 || $ar > 50000) $hibak["ar"] = "500 és 50 000 közötti egész számot írj!";

    if (!$hibak) {
        ment("lemezek.json", cserelId($lemezek, $lemez["id"], ["ar" => $ar]));
        uzen("{$lemez["cim"]}: az új ár " . arFt($ar));
        header("Location: index.php");
        exit;
    }
}

$oldalcim = "Ár átírása";
require "fejlec.php";
?>

<h1 class="h3"><?= e($lemez["cim"]) ?></h1>
<form method="post" novalidate class="col-md-6">
    <?= mezo("Ár (Ft)", "ar", "text", $adat, $hibak) ?>
    <button class="btn btn-dark">Mentés</button>
    <a class="btn btn-outline-secondary" href="index.php">Mégse</a>
</form>

<?php require "lablec.php" ?>
