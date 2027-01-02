<?php
require_once "Lemez.php";

// Minden, ami a lemezek tárolásáról és kereséséről szól
class LemezTar {
    private array $lemezek;                                // Lemez objektumok

    public function __construct(string $fajl) {
        $sorok = json_decode(file_get_contents($fajl), true, 512, JSON_THROW_ON_ERROR);
        $this->lemezek = array_map(fn($sor) => Lemez::tombbol($sor), $sorok);
    }

    public function keres(?int $id): ?Lemez {
        foreach ($this->lemezek as $l) {
            if ($l->id === $id) return $l;
        }
        return null;
    }

    // Az üres feltétel kikapcsolva
    public function szurt(string $q = "", string $mufaj = ""): array {
        $q = mb_strtolower($q);
        return array_filter($this->lemezek, fn($l) =>
            ($q === "" || str_contains(mb_strtolower("$l->cim $l->eloado"), $q))
            && ($mufaj === "" || $l->mufaj === $mufaj)
        );
    }

    public function mufajok(): array {
        $mufajok = array_unique(array_map(fn($l) => $l->mufaj, $this->lemezek));
        sort($mufajok);
        return $mufajok;
    }

    public function hasonlok(Lemez $lemez): array {
        return array_filter($this->szurt(mufaj: $lemez->mufaj), fn($l) => $l->id !== $lemez->id);
    }
}
