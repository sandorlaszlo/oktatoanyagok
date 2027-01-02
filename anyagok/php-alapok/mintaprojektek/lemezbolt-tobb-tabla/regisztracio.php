<?php
require_once "indul.php";
$adat = ["nev" => szoveg($_POST, "nev"), "email" => szoveg($_POST, "email")];
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $jelszo = jelszo($_POST, "jelszo");
    if ($adat["nev"] === "" || mb_strlen($adat["nev"]) > 50) $hibak["nev"] = "A név kötelező, legfeljebb 50 karakter.";
    if (!filter_var($adat["email"], FILTER_VALIDATE_EMAIL) || mb_strlen($adat["email"]) > 100) $hibak["email"] = "Ez nem érvényes e-mail-cím.";
    if (mb_strlen($jelszo) < 8 || strlen($jelszo) > 72) $hibak["jelszo"] = "A jelszó legalább 8 karakter legyen.";

    if (!$hibak) {
        $ujId = $felhasznaloTar->uj($adat["nev"], $adat["email"], $jelszo);
        if ($ujId === null) {
            $hibak["email"] = "Ezzel a címmel már regisztráltak.";
        } else {
            session_regenerate_id(true);
            $_SESSION["ki"] = $ujId;
            uzen("Sikeres regisztráció. Szia, {$adat["nev"]}!");
            header("Location: index.php");
            exit;
        }
    }
}

$oldalcim = "Regisztráció";
require "fejlec.php";
?>

<h1 class="h3">Regisztráció</h1>
<form method="post" novalidate class="col-md-6">
    <?= mezo("Név", "nev", "text", $adat, $hibak) ?>
    <?= mezo("E-mail-cím", "email", "email", $adat, $hibak) ?>
    <?= mezo("Jelszó (legalább 8 karakter)", "jelszo", "password", $adat, $hibak) ?>
    <button class="btn btn-dark">Regisztrálok</button>
</form>

<?php require "lablec.php" ?>
