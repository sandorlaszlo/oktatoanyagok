<?php

namespace App\Enums;

// Egy ötlet lehetséges állapotai. Az adatbázisban az érték (pl. "planned") van,
// a felületen a label() magyar szövege.
enum IdeaStatus: string
{
    case New = 'new';
    case Reviewing = 'reviewing';
    case Planned = 'planned';
    case Done = 'done';
    case Rejected = 'rejected';

    public function label(): string
    {
        return match ($this) {
            self::New => 'beérkezett',
            self::Reviewing => 'vizsgáljuk',
            self::Planned => 'tervezzük',
            self::Done => 'elkészült',
            self::Rejected => 'elutasítva',
        };
    }
}
