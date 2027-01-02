<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");
$lemez = keresId($lemezek, egesz($_GET, "id"));
if ($lemez === null) {
    require "404.php";
    exit;
}

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    ment("lemezek.json", torolId($lemezek, $lemez["id"]));
    header("Location: index.php?kesz=torles");
    exit;
}

$oldalcim = "Törlés";
require "fejlec.php";
?>

<h1 class="h3">Biztosan törlöd?</h1>
<p><b><?= e($lemez["cim"]) ?></b>, <?= e($lemez["eloado"]) ?></p>
<form method="post">
    <button class="btn btn-danger">Igen, törlöm</button>
    <a class="btn btn-outline-secondary" href="index.php">Mégsem</a>
</form>

<?php require "lablec.php" ?>
