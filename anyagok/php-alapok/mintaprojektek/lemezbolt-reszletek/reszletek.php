<?php
require_once "functions.php";
$lemezek = betolt("lemezek.json");

$lemez = keresId($lemezek, egesz($_GET, "id"));
if ($lemez === null) {
    require "404.php";
    exit;
}

// Hasonló lemezek: van közös műfajuk, de nem maga a lemez
$hasonlok = array_filter($lemezek, fn($l) =>
    $l["id"] !== $lemez["id"] && array_intersect($l["mufajok"], $lemez["mufajok"])
);

$oldalcim = $lemez["cim"];
require "fejlec.php";
?>

<p><a href="<?= e(listaCim()) ?>">← Vissza a listához</a></p>

<div class="card mb-4">
    <div class="card-body">
        <h1 class="h3"><?= e($lemez["cim"]) ?></h1>
        <p class="text-body-secondary"><?= e($lemez["eloado"]) ?>, <?= $lemez["ev"] ?></p>
        <p>
            <?php foreach ($lemez["mufajok"] as $m): ?>
                <a class="badge text-bg-light border text-decoration-none" href="index.php?mufaj=<?= e(urlencode($m)) ?>"><?= e($m) ?></a>
            <?php endforeach ?>
        </p>
        <ol>
            <?php foreach ($lemez["dalok"] as $dal): ?>
                <li><?= e($dal) ?></li>
            <?php endforeach ?>
        </ol>
        <p class="h5"><?= arFt($lemez["ar"]) ?></p>
    </div>
</div>

<?php if ($hasonlok): ?>
    <h2 class="h5">Hasonló lemezek</h2>
    <ul>
        <?php foreach ($hasonlok as $h): ?>
            <li><a href="<?= e(reszletekCim($h["id"])) ?>"><?= e($h["cim"]) ?></a></li>
        <?php endforeach ?>
    </ul>
<?php endif ?>

<?php require "lablec.php" ?>
