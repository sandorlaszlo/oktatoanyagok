<?php

use Illuminate\Foundation\Testing\RefreshDatabase;
use Tests\TestCase;

pest()->extend(TestCase::class)
    ->use(RefreshDatabase::class)
    // A tesztekhez nem kell npm run build
    ->beforeEach(fn () => $this->withoutVite())
    ->in('Feature');
