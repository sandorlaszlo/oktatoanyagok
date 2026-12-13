<?php

namespace App\Support;

class ReadingTime
{
    /**
     * Hány perc alatt olvasható el egy szöveg (legalább 1 perc).
     */
    public static function minutes(string $text, int $wordsPerMinute = 200): int
    {
        // A szöveget szóközök (és sortörések) mentén szavakra bontjuk
        $words = preg_split('/\s+/', trim($text), -1, PREG_SPLIT_NO_EMPTY);

        return max(1, (int) ceil(count($words) / $wordsPerMinute));
    }
}
