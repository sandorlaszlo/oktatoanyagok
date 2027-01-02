<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $lemez = keresId($lemezek, egesz($_POST, "id"));
    $muvelet = szoveg($_POST, "muvelet");

    if ($lemez !== null) {
        $db = kosarban($lemez["id"]);
        if ($muvelet === "plusz" && $db < $lemez["keszlet"]) {
            kosarbaTesz($lemez["id"], $db + 1);
            if ($db === 0) uzen("A kosárba került: " . $lemez["cim"]);
        }
        if ($muvelet === "minusz") kosarbaTesz($lemez["id"], $db - 1);
        if ($muvelet === "torol") kosarbaTesz($lemez["id"], 0);
    }
    header("Location: kosar.php");
    exit;
}

$tetelek = kosarTetelek($lemezek);
$osszesen = array_sum(array_column($tetelek, "osszeg"));

$oldalcim = "Kosár";
require "fejlec.php";
?>

<h1 class="h3">Kosár</h1>
<?php if (!$tetelek): ?>
    <p>A kosarad üres. <a href="index.php">Válogass a lemezek között!</a></p>
<?php else: ?>
    <table class="table bg-white align-middle">
        <?php foreach ($tetelek as $t): ?>
            <tr>
                <td><b><?= e($t["cim"]) ?></b><br><small><?= arFt($t["ar"]) ?> / db</small></td>
                <td>
                    <form method="post" class="d-flex gap-2 align-items-center">
                        <input type="hidden" name="id" value="<?= $t["id"] ?>">
                        <button class="btn btn-sm btn-outline-dark" name="muvelet" value="minusz" aria-label="Eggyel kevesebb">−</button>
                        <?= $t["db"] ?>
                        <button class="btn btn-sm btn-outline-dark" name="muvelet" value="plusz" aria-label="Eggyel több" <?= $t["db"] >= $t["keszlet"] ? "disabled" : "" ?>>+</button>
                        <button class="btn btn-sm btn-outline-danger" name="muvelet" value="torol">Törlés</button>
                    </form>
                </td>
                <td class="text-end"><?= arFt($t["osszeg"]) ?></td>
            </tr>
        <?php endforeach ?>
        <tr><th colspan="2">Összesen</th><th class="text-end"><?= arFt($osszesen) ?></th></tr>
    </table>
    <form method="post" action="rendeles.php"><button class="btn btn-dark">Megrendelem</button></form>
<?php endif ?>

<?php require "lablec.php" ?>
