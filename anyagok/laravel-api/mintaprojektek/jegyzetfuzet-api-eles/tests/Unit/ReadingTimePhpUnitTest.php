<?php

namespace Tests\Unit;

use App\Support\ReadingTime;
use PHPUnit\Framework\Attributes\DataProvider;
use PHPUnit\Framework\Attributes\Test;
use PHPUnit\Framework\TestCase;

class ReadingTimePhpUnitTest extends TestCase
{
    public function test_ures_szoveg_is_legalabb_1_perc(): void
    {
        $this->assertSame(1, ReadingTime::minutes(''));
    }

    #[Test]
    public function kétszáz_szó_1_perc_kétszázegy_már_2_perc(): void
    {
        $this->assertSame(1, ReadingTime::minutes(str_repeat('szó ', 200)));
        $this->assertSame(2, ReadingTime::minutes(str_repeat('szó ', 201)));
    }

    public static function sebessegek(): array
    {
        return [
            'lassú olvasó' => [450, 150, 3],
            'gyors olvasó' => [450, 300, 2],
            'pont kerek' => [600, 300, 2],
        ];
    }

    #[DataProvider('sebessegek')]
    public function test_az_olvasasi_sebesseg_megadhato(int $words, int $speed, int $expected): void
    {
        $text = str_repeat('szó ', $words);

        $this->assertSame($expected, ReadingTime::minutes($text, $speed));
    }
}
