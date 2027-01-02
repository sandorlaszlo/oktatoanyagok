<?php
require_once "functions.php";
kellBelepes();
$en = felhasznalo();
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $uj = jelszo($_POST, "uj");
    if (!password_verify(jelszo($_POST, "regi"), $en["jelszo"])) $hibak["regi"] = "Nem ez a mostani jelszavad.";
    if (mb_strlen($uj) < 8 || strlen($uj) > 72) $hibak["uj"] = "Az új jelszó legalább 8 karakter legyen.";

    if (!$hibak) {
        ment("felhasznalok.json", cserelId(betolt("felhasznalok.json"), $en["id"], ["jelszo" => password_hash($uj, PASSWORD_DEFAULT)]));
        uzen("Az új jelszavad mostantól él.");
        header("Location: index.php");
        exit;
    }
}

$oldalcim = "Profil";
require "fejlec.php";
?>

<h1 class="h3"><?= e($en["nev"]) ?></h1>
<p><?= e($en["email"]) ?>, <?= admin() ? "admin" : "vevő" ?></p>
<form method="post" novalidate class="col-md-6">
    <?= mezo("Mostani jelszó", "regi", "password", [], $hibak) ?>
    <?= mezo("Új jelszó", "uj", "password", [], $hibak) ?>
    <button class="btn btn-dark">Jelszócsere</button>
</form>

<?php require "lablec.php" ?>
