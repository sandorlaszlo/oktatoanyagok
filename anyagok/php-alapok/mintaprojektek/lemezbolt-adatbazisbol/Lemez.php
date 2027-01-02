<?php

class Lemez {
    public function __construct(
        public readonly int $id,
        public string $cim,
        public string $eloado,
        public string $mufaj,
        public int $ev,
        public int $ar,
        public int $keszlet = 0,
    ) {}

    public static function tombbol(array $sor): Lemez {
        return new Lemez($sor["id"], $sor["cim"], $sor["eloado"], $sor["mufaj"], $sor["ev"], $sor["ar"], $sor["keszlet"] ?? 0);
    }

    public function arFt(): string {
        return number_format($this->ar, 0, ",", " ") . " Ft";
    }

    public function kaphato(): bool {
        return $this->keszlet > 0;
    }
}
