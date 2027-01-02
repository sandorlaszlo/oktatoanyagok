<?php
require_once "functions.php";
$felhasznalok = betolt("felhasznalok.json");
$adat = ["nev" => "", "email" => ""];
$hibak = [];

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $adat = ["nev" => szoveg($_POST, "nev"), "email" => mb_strtolower(szoveg($_POST, "email"))];
    $jelszo = jelszo($_POST, "jelszo");

    if ($adat["nev"] === "") $hibak["nev"] = "A név kötelező.";
    if (filter_var($adat["email"], FILTER_VALIDATE_EMAIL) === false) $hibak["email"] = "Ez nem érvényes e-mail-cím.";
    elseif (in_array($adat["email"], array_column($felhasznalok, "email"), true)) $hibak["email"] = "Ezzel a címmel már regisztráltak.";
    if (mb_strlen($jelszo) < 8) $hibak["jelszo"] = "A jelszó legalább 8 karakter legyen.";
    elseif (strlen($jelszo) > 72) $hibak["jelszo"] = "Ez a jelszó túl hosszú.";
    elseif ($jelszo !== jelszo($_POST, "jelszo2")) $hibak["jelszo2"] = "A két jelszó nem egyezik.";

    if (!$hibak) {
        $id = kovetkezoId($felhasznalok);
        $felhasznalok[] = ["id" => $id, ...$adat, "jelszo" => password_hash($jelszo, PASSWORD_DEFAULT), "szerep" => "vevo"];
        ment("felhasznalok.json", $felhasznalok);

        session_regenerate_id(true);
        $_SESSION["ki"] = $id;                         // rögtön be is lép
        uzen("Sikeres regisztráció. Szia, {$adat["nev"]}!");
        header("Location: index.php");
        exit;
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
    <?= mezo("Jelszó még egyszer", "jelszo2", "password", $adat, $hibak) ?>
    <button class="btn btn-dark">Regisztrálok</button>
</form>

<?php require "lablec.php" ?>
