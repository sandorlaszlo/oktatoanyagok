<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('attachments', function (Blueprint $table) {
            $table->id();
            $table->foreignId('note_id')->constrained()->cascadeOnDelete();
            // Az eredeti fájlnév csak megjelenítésre és letöltéshez kell
            $table->string('original_name');
            // Hol van a fájl a tárolón belül (pl. attachments/5/Xk3p….pdf)
            $table->string('path');
            $table->string('mime_type', 100);
            $table->unsignedInteger('size'); // bájtban
            $table->timestamps();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('attachments');
    }
};
