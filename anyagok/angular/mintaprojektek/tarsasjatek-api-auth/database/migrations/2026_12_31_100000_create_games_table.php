<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    // A társasjátékok táblája. Az oszlopnevek snake_case-ek (Laravel szokás),
    // a JSON-ban a GameResource camelCase kulcsokká alakítja őket (minPlayers).
    public function up(): void
    {
        Schema::create('games', function (Blueprint $table) {
            $table->id();
            $table->string('name', 40)->unique();
            $table->string('category', 40);
            $table->unsignedTinyInteger('min_players');
            $table->unsignedTinyInteger('max_players');
            $table->unsignedSmallInteger('play_time'); // perc
            $table->unsignedTinyInteger('rating');     // 1–5
            $table->json('tags');                      // pl. ["kártya","csapatmunka"]
            $table->boolean('lent')->default(false);   // kölcsön van-e adva
            $table->unsignedInteger('price');          // forint
            $table->date('purchased_at');
            $table->timestamps();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('games');
    }
};
