<?php
require_once "functions.php";
$adat = ["email" => ""];
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat["email"] = mb_strtolower(szoveg($_POST, "email"));
    $ki = beleptet(betolt("felhasznalok.json"), $adat["email"], jelszo($_POST, "jelszo"));

    if ($ki !== null) {
        $hova = $_SESSION["vissza"] ?? "index.php";
        unset($_SESSION["vissza"]);
        session_regenerate_id(true);
        $_SESSION["ki"] = $ki["id"];
        uzen("Szia, {$ki["nev"]}!");
        header("Location: $hova");
        exit;
    }
    $hibak["email"] = "Hibás e-mail-cím vagy jelszó.";
}

$oldalcim = "Belépés";
require "fejlec.php";
?>

<h1 class="h3">Belépés</h1>
<form method="post" novalidate class="col-md-6">
    <?= mezo("E-mail-cím", "email", "email", $adat, $hibak) ?>
    <?= mezo("Jelszó", "jelszo", "password", $adat, $hibak) ?>
    <button class="btn btn-dark">Belépek</button>
    <a class="btn btn-link" href="regisztracio.php">Még nincs fiókom</a>
</form>

<?php require "lablec.php" ?>
