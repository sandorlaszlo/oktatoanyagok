<?php
require_once "functions.php";
$tetelek = kosarTetelek(betolt("lemezek.json"));

// Ide csak a kosár gombja vezet. Üres kosárból vagy a címsorból érkezve nincs mit tenni
if ($_SERVER["REQUEST_METHOD"] === "POST" && $tetelek) {
    $rendelesek = betolt("rendelesek.json");
    $rendelesek[] = [
        "id" => kovetkezoId($rendelesek),
        "ido" => date("Y-m-d H:i"),
        "tetelek" => array_map(fn($t) => ["id" => $t["id"], "cim" => $t["cim"], "ar" => $t["ar"], "db" => $t["db"]], $tetelek),
        "osszeg" => array_sum(array_column($tetelek, "osszeg")),
    ];
    ment("rendelesek.json", $rendelesek);

    $_SESSION["kosar"] = [];
    uzen("Köszönjük a rendelést! A sorszáma: " . end($rendelesek)["id"]);
}
header("Location: index.php");
exit;
