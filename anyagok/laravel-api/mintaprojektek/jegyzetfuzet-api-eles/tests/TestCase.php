<?php

namespace Tests;

use Illuminate\Contracts\Auth\Authenticatable;
use Illuminate\Foundation\Testing\TestCase as BaseTestCase;
use Laravel\Sanctum\Sanctum;

abstract class TestCase extends BaseTestCase
{
    // 11. rész: az actingAs($user, 'sanctum') "teljes jogú tokennel" jelentkeztessen be.
    // Enélkül a felhasználónak nincs tokenje, és az abilities middleware 401-et adna.
    public function actingAs(Authenticatable $user, $guard = null)
    {
        if ($guard === 'sanctum') {
            Sanctum::actingAs($user, ['*']);

            return $this;
        }

        return parent::actingAs($user, $guard);
    }
}
