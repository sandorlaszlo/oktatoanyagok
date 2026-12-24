<?php

// Csak azok az üzenetek vannak itt, amelyeket az Ötletláda használ.
// A teljes angol lista: php artisan lang:publish
return [
    'required' => 'A(z) :attribute megadása kötelező.',
    'string' => 'A(z) :attribute csak szöveg lehet.',
    'integer' => 'A(z) :attribute csak egész szám lehet.',
    'exists' => 'A kiválasztott :attribute nem létezik.',
    'unique' => 'Ez a(z) :attribute már foglalt.',
    'email' => 'A(z) :attribute nem érvényes e-mail-cím.',
    'confirmed' => 'A két :attribute nem egyezik.',
    'enum' => 'A kiválasztott :attribute nem létezik.',
    'min' => [
        'string' => 'A(z) :attribute legalább :min karakter legyen.',
    ],
    'max' => [
        'string' => 'A(z) :attribute legfeljebb :max karakter lehet.',
    ],

    // A mezők magyar neve az üzenetekben
    'attributes' => [
        'title' => 'cím',
        'category_id' => 'kategória',
        'body' => 'leírás',
        'comment' => 'hozzászólás',
        'status' => 'állapot',
        'name' => 'név',
        'email' => 'e-mail-cím',
        'password' => 'jelszó',
    ],
];
