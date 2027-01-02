<?php $uzenet = uzenet(); $en = felhasznalo(); ?>
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= e($oldalcim ?? "Üdvözlünk") ?> – Lemezbolt</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light">
    <nav class="navbar navbar-dark bg-dark mb-4">
        <div class="container">
            <a class="navbar-brand" href="index.php">Lemezbolt</a>
            <?php if ($en !== null): ?>
                <form method="post" action="kilepes.php" class="d-flex gap-2 align-items-center">
                    <a class="link-light" href="profil.php"><?= e($en["nev"]) ?></a>
                    <button class="btn btn-outline-light btn-sm">Kilépés</button>
                </form>
            <?php else: ?>
                <a class="btn btn-outline-light btn-sm" href="belepes.php">Belépés</a>
            <?php endif ?>
        </div>
    </nav>
    <main class="container">
        <?php if ($uzenet !== null): ?>
            <div class="alert alert-success"><?= e($uzenet) ?></div>
        <?php endif ?>
