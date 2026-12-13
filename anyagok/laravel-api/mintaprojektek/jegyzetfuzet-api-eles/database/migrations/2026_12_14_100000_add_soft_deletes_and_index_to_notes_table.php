<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::table('notes', function (Blueprint $table) {
            // Soft delete: törléskor csak a deleted_at kap értéket
            $table->softDeletes();

            // Összetett index a leggyakoribb lekérdezéshez:
            // "egy felhasználó jegyzetei, legújabb elöl"
            $table->index(['user_id', 'created_at']);
        });
    }

    public function down(): void
    {
        Schema::table('notes', function (Blueprint $table) {
            $table->dropIndex(['user_id', 'created_at']);
            $table->dropSoftDeletes();
        });
    }
};
