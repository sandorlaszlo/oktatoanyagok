<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Model;

#[Fillable(['title', 'votes'])]
class Idea extends Model
{
    // Itt a szavazat csak egy számláló, hogy a gombra figyelhessünk.
    // Az Ötletládában külön votes tábla van.
    protected $attributes = [
        'votes' => 0,
    ];
}
