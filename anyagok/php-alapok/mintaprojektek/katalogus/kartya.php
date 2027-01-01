<div class="col">
    <div class="card h-100 <?= $lemez["keszlet"] === 0 ? "opacity-50" : "" ?>">
        <img src="<?= e($lemez["borito"] ?? "boritok/nincs.svg") ?>" alt="<?= e($lemez["cim"]) ?> borítója" class="card-img-top">
        <div class="card-body d-flex flex-column">
            <h2 class="h6 mb-0"><?= e($lemez["cim"]) ?></h2>
            <p class="small text-body-secondary"><?= e($lemez["eloado"]) ?></p>
            <p class="mb-2">
                <?php foreach ($lemez["mufajok"] as $mufaj): ?>
                    <?= jelveny($mufaj, "light") ?>
                <?php endforeach ?>
            </p>
            <div class="mt-auto d-flex justify-content-between align-items-center">
                <b><?= arFt($lemez["ar"]) ?></b>
                <?= keszletJelveny($lemez["keszlet"]) ?>
            </div>
        </div>
    </div>
</div>
