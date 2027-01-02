<?php
require_once "indul.php";
$lemez = $tar->keres(egesz($_GET, "id"));
if ($lemez === null) {
    require "404.php";
    exit;
}

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $tar->torol($lemez->id);
    uzen("A lemezt töröltük: $lemez->cim");
    header("Location: index.php");
    exit;
}

$oldalcim = "Törlés";
require "fejlec.php";
?>

<h1 class="h3">Biztosan törlöd?</h1>
<p><b><?= e($lemez->cim) ?></b>, <?= e($lemez->eloado) ?></p>
<form method="post">
    <button class="btn btn-danger">Igen, törlöm</button>
    <a class="btn btn-outline-secondary" href="index.php">Mégsem</a>
</form>

<?php require "lablec.php" ?>
