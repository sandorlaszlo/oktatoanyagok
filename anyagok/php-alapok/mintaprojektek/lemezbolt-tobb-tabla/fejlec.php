<?php $uzenet = uzenet() ?>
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
            <?php if ($en): ?>
                <form method="post" action="belepes.php" class="text-light"><?= e($en["nev"]) ?> <button class="btn btn-outline-light btn-sm ms-2" name="kilepes">Kilépés</button></form>
            <?php else: ?>
                <a class="btn btn-outline-light btn-sm" href="belepes.php">Belépés</a>
            <?php endif ?>
        </div>
    </nav>
    <main class="container">
        <?php if ($uzenet !== null): ?>
            <div class="alert alert-success"><?= e($uzenet) ?></div>
        <?php endif ?>
