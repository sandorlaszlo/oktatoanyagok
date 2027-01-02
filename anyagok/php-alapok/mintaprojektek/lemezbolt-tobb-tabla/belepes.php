<?php
require_once "indul.php";
$adat = ["email" => szoveg($_POST, "email")];
$hibak = [];

if (isset($_POST["kilepes"])) {
    session_regenerate_id(true);
    $_SESSION = [];
    uzen("Kiléptél. Viszlát!");
    header("Location: index.php");
    exit;
}
if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $ki = $felhasznaloTar->beleptet($adat["email"], jelszo($_POST, "jelszo"));
    if ($ki !== null) {
        session_regenerate_id(true);
        $_SESSION["ki"] = $ki["id"];
        uzen("Szia, {$ki["nev"]}!");
        header("Location: index.php");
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
