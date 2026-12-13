<?php

return [

    /*
    |--------------------------------------------------------------------------
    | Validációs üzenetek (magyar)
    |--------------------------------------------------------------------------
    |
    | A Laravel beépített angol üzeneteinek magyar fordítása.
    | Az :attribute helyére a lenti 'attributes' tömbből kerül a mező magyar neve.
    |
    */

    'accepted' => 'A(z) :attribute mezőt el kell fogadni.',
    'accepted_if' => 'A(z) :attribute mezőt el kell fogadni, ha a(z) :other értéke :value.',
    'active_url' => 'A(z) :attribute mezőnek érvényes URL-nek kell lennie.',
    'after' => 'A(z) :attribute mezőnek :date utáni dátumnak kell lennie.',
    'after_or_equal' => 'A(z) :attribute mezőnek :date vagy későbbi dátumnak kell lennie.',
    'alpha' => 'A(z) :attribute mező csak betűket tartalmazhat.',
    'alpha_dash' => 'A(z) :attribute mező csak betűket, számokat, kötőjelet és aláhúzást tartalmazhat.',
    'alpha_num' => 'A(z) :attribute mező csak betűket és számokat tartalmazhat.',
    'any_of' => 'A(z) :attribute mező értéke érvénytelen.',
    'array' => 'A(z) :attribute mezőnek tömbnek kell lennie.',
    'array_keys' => 'A(z) :attribute mező csak a következő kulcsokat tartalmazhatja: :values.',
    'ascii' => 'A(z) :attribute mező csak egybájtos alfanumerikus karaktereket és szimbólumokat tartalmazhat.',
    'base64' => 'A(z) :attribute mezőnek érvényes Base64 szövegnek kell lennie.',
    'before' => 'A(z) :attribute mezőnek :date előtti dátumnak kell lennie.',
    'before_or_equal' => 'A(z) :attribute mezőnek :date vagy korábbi dátumnak kell lennie.',
    'between' => [
        'array' => 'A(z) :attribute mezőnek :min és :max közötti elemet kell tartalmaznia.',
        'file' => 'A(z) :attribute mező mérete :min és :max kilobájt között kell legyen.',
        'numeric' => 'A(z) :attribute mező értéke :min és :max között kell legyen.',
        'string' => 'A(z) :attribute mező hossza :min és :max karakter között kell legyen.',
    ],
    'boolean' => 'A(z) :attribute mező értéke csak igaz vagy hamis lehet.',
    'can' => 'A(z) :attribute mező nem engedélyezett értéket tartalmaz.',
    'confirmed' => 'A(z) :attribute mező megerősítése nem egyezik.',
    'contains' => 'A(z) :attribute mezőből hiányzik egy kötelező érték.',
    'current_password' => 'A jelszó helytelen.',
    'date' => 'A(z) :attribute mezőnek érvényes dátumnak kell lennie.',
    'date_equals' => 'A(z) :attribute mezőnek :date dátummal egyenlőnek kell lennie.',
    'date_format' => 'A(z) :attribute mezőnek a következő formátumúnak kell lennie: :format.',
    'decimal' => 'A(z) :attribute mezőnek :decimal tizedesjegyet kell tartalmaznia.',
    'declined' => 'A(z) :attribute mezőt el kell utasítani.',
    'declined_if' => 'A(z) :attribute mezőt el kell utasítani, ha a(z) :other értéke :value.',
    'different' => 'A(z) :attribute és a(z) :other mező értéke nem lehet azonos.',
    'digits' => 'A(z) :attribute mezőnek :digits számjegyből kell állnia.',
    'digits_between' => 'A(z) :attribute mezőnek :min és :max közötti számjegyből kell állnia.',
    'dimensions' => 'A(z) :attribute mező képmérete nem megfelelő.',
    'distinct' => 'A(z) :attribute mező értéke ismétlődik.',
    'doesnt_contain' => 'A(z) :attribute mező nem tartalmazhatja a következők egyikét sem: :values.',
    'doesnt_end_with' => 'A(z) :attribute mező nem végződhet a következők egyikével: :values.',
    'doesnt_start_with' => 'A(z) :attribute mező nem kezdődhet a következők egyikével: :values.',
    'email' => 'A(z) :attribute mezőnek érvényes e-mail-címnek kell lennie.',
    'encoding' => 'A(z) :attribute mező kódolásának :encoding kell lennie.',
    'ends_with' => 'A(z) :attribute mezőnek a következők egyikével kell végződnie: :values.',
    'enum' => 'A kiválasztott :attribute érvénytelen.',
    'exists' => 'A kiválasztott :attribute érvénytelen.',
    'extensions' => 'A(z) :attribute mező kiterjesztése a következők egyike kell legyen: :values.',
    'file' => 'A(z) :attribute mezőnek fájlnak kell lennie.',
    'filled' => 'A(z) :attribute mező nem lehet üres.',
    'gt' => [
        'array' => 'A(z) :attribute mezőnek több mint :value elemet kell tartalmaznia.',
        'file' => 'A(z) :attribute mező mérete nagyobb kell legyen, mint :value kilobájt.',
        'numeric' => 'A(z) :attribute mező értéke nagyobb kell legyen, mint :value.',
        'string' => 'A(z) :attribute mező hosszabb kell legyen, mint :value karakter.',
    ],
    'gte' => [
        'array' => 'A(z) :attribute mezőnek legalább :value elemet kell tartalmaznia.',
        'file' => 'A(z) :attribute mező mérete legalább :value kilobájt kell legyen.',
        'numeric' => 'A(z) :attribute mező értéke legalább :value kell legyen.',
        'string' => 'A(z) :attribute mező legalább :value karakter hosszú kell legyen.',
    ],
    'hex_color' => 'A(z) :attribute mezőnek érvényes hexadecimális színkódnak kell lennie.',
    'image' => 'A(z) :attribute mezőnek képnek kell lennie.',
    'in' => 'A kiválasztott :attribute érvénytelen.',
    'in_array' => 'A(z) :attribute mező értékének szerepelnie kell ebben: :other.',
    'in_array_keys' => 'A(z) :attribute mezőnek tartalmaznia kell legalább egyet a következő kulcsok közül: :values.',
    'integer' => 'A(z) :attribute mezőnek egész számnak kell lennie.',
    'ip' => 'A(z) :attribute mezőnek érvényes IP-címnek kell lennie.',
    'ipv4' => 'A(z) :attribute mezőnek érvényes IPv4-címnek kell lennie.',
    'ipv6' => 'A(z) :attribute mezőnek érvényes IPv6-címnek kell lennie.',
    'json' => 'A(z) :attribute mezőnek érvényes JSON szövegnek kell lennie.',
    'list' => 'A(z) :attribute mezőnek listának kell lennie.',
    'lowercase' => 'A(z) :attribute mező csak kisbetűket tartalmazhat.',
    'lt' => [
        'array' => 'A(z) :attribute mezőnek kevesebb mint :value elemet kell tartalmaznia.',
        'file' => 'A(z) :attribute mező mérete kisebb kell legyen, mint :value kilobájt.',
        'numeric' => 'A(z) :attribute mező értéke kisebb kell legyen, mint :value.',
        'string' => 'A(z) :attribute mező rövidebb kell legyen, mint :value karakter.',
    ],
    'lte' => [
        'array' => 'A(z) :attribute mező legfeljebb :value elemet tartalmazhat.',
        'file' => 'A(z) :attribute mező mérete legfeljebb :value kilobájt lehet.',
        'numeric' => 'A(z) :attribute mező értéke legfeljebb :value lehet.',
        'string' => 'A(z) :attribute mező legfeljebb :value karakter hosszú lehet.',
    ],
    'mac_address' => 'A(z) :attribute mezőnek érvényes MAC-címnek kell lennie.',
    'max' => [
        'array' => 'A(z) :attribute mező legfeljebb :max elemet tartalmazhat.',
        'file' => 'A(z) :attribute mező mérete legfeljebb :max kilobájt lehet.',
        'numeric' => 'A(z) :attribute mező értéke legfeljebb :max lehet.',
        'string' => 'A(z) :attribute mező legfeljebb :max karakter hosszú lehet.',
    ],
    'max_digits' => 'A(z) :attribute mező legfeljebb :max számjegyből állhat.',
    'mimes' => 'A(z) :attribute mező típusa a következők egyike kell legyen: :values.',
    'mimetypes' => 'A(z) :attribute mező típusa a következők egyike kell legyen: :values.',
    'min' => [
        'array' => 'A(z) :attribute mezőnek legalább :min elemet kell tartalmaznia.',
        'file' => 'A(z) :attribute mező mérete legalább :min kilobájt kell legyen.',
        'numeric' => 'A(z) :attribute mező értéke legalább :min kell legyen.',
        'string' => 'A(z) :attribute mező legalább :min karakter hosszú kell legyen.',
    ],
    'min_digits' => 'A(z) :attribute mezőnek legalább :min számjegyből kell állnia.',
    'missing' => 'A(z) :attribute mező nem szerepelhet.',
    'missing_if' => 'A(z) :attribute mező nem szerepelhet, ha a(z) :other értéke :value.',
    'missing_unless' => 'A(z) :attribute mező nem szerepelhet, kivéve ha a(z) :other értéke :value.',
    'missing_with' => 'A(z) :attribute mező nem szerepelhet, ha a(z) :values jelen van.',
    'missing_with_all' => 'A(z) :attribute mező nem szerepelhet, ha a(z) :values jelen vannak.',
    'multiple_of' => 'A(z) :attribute mező értékének :value többszörösének kell lennie.',
    'not_in' => 'A kiválasztott :attribute érvénytelen.',
    'not_regex' => 'A(z) :attribute mező formátuma érvénytelen.',
    'numeric' => 'A(z) :attribute mezőnek számnak kell lennie.',
    'password' => [
        'letters' => 'A(z) :attribute mezőnek legalább egy betűt kell tartalmaznia.',
        'mixed' => 'A(z) :attribute mezőnek legalább egy kis- és egy nagybetűt kell tartalmaznia.',
        'numbers' => 'A(z) :attribute mezőnek legalább egy számot kell tartalmaznia.',
        'symbols' => 'A(z) :attribute mezőnek legalább egy szimbólumot kell tartalmaznia.',
        'uncompromised' => 'A megadott :attribute szerepelt egy adatszivárgásban. Kérjük, válasszon másikat.',
    ],
    'present' => 'A(z) :attribute mezőnek szerepelnie kell.',
    'present_if' => 'A(z) :attribute mezőnek szerepelnie kell, ha a(z) :other értéke :value.',
    'present_unless' => 'A(z) :attribute mezőnek szerepelnie kell, kivéve ha a(z) :other értéke :value.',
    'present_with' => 'A(z) :attribute mezőnek szerepelnie kell, ha a(z) :values jelen van.',
    'present_with_all' => 'A(z) :attribute mezőnek szerepelnie kell, ha a(z) :values jelen vannak.',
    'prohibited' => 'A(z) :attribute mező nem engedélyezett.',
    'prohibited_if' => 'A(z) :attribute mező nem engedélyezett, ha a(z) :other értéke :value.',
    'prohibited_if_accepted' => 'A(z) :attribute mező nem engedélyezett, ha a(z) :other el van fogadva.',
    'prohibited_if_declined' => 'A(z) :attribute mező nem engedélyezett, ha a(z) :other el van utasítva.',
    'prohibited_unless' => 'A(z) :attribute mező csak akkor engedélyezett, ha a(z) :other értéke a következők egyike: :values.',
    'prohibits' => 'A(z) :attribute mező mellett a(z) :other nem szerepelhet.',
    'regex' => 'A(z) :attribute mező formátuma érvénytelen.',
    'required' => 'A(z) :attribute mező kitöltése kötelező.',
    'required_array_keys' => 'A(z) :attribute mezőnek tartalmaznia kell a következőket: :values.',
    'required_if' => 'A(z) :attribute mező kötelező, ha a(z) :other értéke :value.',
    'required_if_accepted' => 'A(z) :attribute mező kötelező, ha a(z) :other el van fogadva.',
    'required_if_declined' => 'A(z) :attribute mező kötelező, ha a(z) :other el van utasítva.',
    'required_unless' => 'A(z) :attribute mező kötelező, kivéve ha a(z) :other értéke a következők egyike: :values.',
    'required_with' => 'A(z) :attribute mező kötelező, ha a(z) :values jelen van.',
    'required_with_all' => 'A(z) :attribute mező kötelező, ha a(z) :values jelen vannak.',
    'required_without' => 'A(z) :attribute mező kötelező, ha a(z) :values nincs megadva.',
    'required_without_all' => 'A(z) :attribute mező kötelező, ha a(z) :values egyike sincs megadva.',
    'same' => 'A(z) :attribute és a(z) :other mezőnek egyeznie kell.',
    'size' => [
        'array' => 'A(z) :attribute mezőnek :size elemet kell tartalmaznia.',
        'file' => 'A(z) :attribute mező mérete :size kilobájt kell legyen.',
        'numeric' => 'A(z) :attribute mező értéke :size kell legyen.',
        'string' => 'A(z) :attribute mező :size karakter hosszú kell legyen.',
    ],
    'starts_with' => 'A(z) :attribute mezőnek a következők egyikével kell kezdődnie: :values.',
    'string' => 'A(z) :attribute mezőnek szövegnek kell lennie.',
    'timezone' => 'A(z) :attribute mezőnek érvényes időzónának kell lennie.',
    'unique' => 'A(z) :attribute már foglalt.',
    'uploaded' => 'A(z) :attribute feltöltése nem sikerült.',
    'uppercase' => 'A(z) :attribute mező csak nagybetűket tartalmazhat.',
    'url' => 'A(z) :attribute mezőnek érvényes URL-nek kell lennie.',
    'ulid' => 'A(z) :attribute mezőnek érvényes ULID-nek kell lennie.',
    'uuid' => 'A(z) :attribute mezőnek érvényes UUID-nek kell lennie.',

    /*
    |--------------------------------------------------------------------------
    | Egyedi üzenetek mezőnként
    |--------------------------------------------------------------------------
    |
    | Formátum: 'mezőnév' => ['szabály' => 'üzenet']
    |
    */

    'custom' => [
        'attribute-name' => [
            'rule-name' => 'custom-message',
        ],
    ],

    /*
    |--------------------------------------------------------------------------
    | Mezőnevek magyarul
    |--------------------------------------------------------------------------
    |
    | Az üzenetekben a technikai mezőnév (pl. "price") helyett ez jelenik meg (pl. "ár").
    | A "*" a tömbök minden elemére illeszkedik.
    |
    */

    'attributes' => [
        // Parkolók
        'name' => 'név',
        'address' => 'cím',
        'hourly_rate' => 'óradíj',
        'free_spaces' => 'szabad helyek száma',
        // Parkolások
        'parking_lot_id' => 'parkoló',
        'license_plate' => 'rendszám',
        'arrived_at' => 'érkezés ideje',
        'left_at' => 'távozás ideje',
        'fee' => 'díj',
        // A /parkings szűrési paraméterei
        'plate' => 'rendszámrészlet',
        'active' => 'csak aktív',
        'date' => 'dátum',
        'sort' => 'rendezés',
        'per_page' => 'oldalankénti darabszám',
    ],

];
