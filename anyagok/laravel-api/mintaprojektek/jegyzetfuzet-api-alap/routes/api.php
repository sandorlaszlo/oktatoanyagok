<?php

use App\Http\Controllers\CategoryController;
use App\Http\Controllers\NoteController;
use App\Http\Controllers\TagController;
use Illuminate\Support\Facades\Route;

// Az öt alap végpont egy sorban: index, store, show, update, destroy
Route::apiResource('categories', CategoryController::class);
Route::get('categories/{category}/notes', [CategoryController::class, 'notes']);

// Saját végpont: több jegyzet áthelyezése egy másik kategóriába
Route::post('notes/move', [NoteController::class, 'move']);
Route::apiResource('notes', NoteController::class);

Route::apiResource('tags', TagController::class)->only(['index', 'store']);
