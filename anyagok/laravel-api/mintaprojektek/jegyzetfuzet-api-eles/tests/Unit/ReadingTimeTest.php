<?php

use App\Support\ReadingTime;

test('üres szöveg is legalább 1 perc', function () {
    expect(ReadingTime::minutes(''))->toBe(1);
});

test('200 szó 1 perc, 201 szó már 2 perc', function () {
    $text200 = str_repeat('szó ', 200);
    $text201 = str_repeat('szó ', 201);

    expect(ReadingTime::minutes($text200))->toBe(1);
    expect(ReadingTime::minutes($text201))->toBe(2);
});

test('az olvasási sebesség megadható', function (int $words, int $speed, int $expected) {
    $text = str_repeat('szó ', $words);

    expect(ReadingTime::minutes($text, $speed))->toBe($expected);
})->with([
    'lassú olvasó' => [450, 150, 3],
    'gyors olvasó' => [450, 300, 2],
    'pont kerek' => [600, 300, 2],
]);
