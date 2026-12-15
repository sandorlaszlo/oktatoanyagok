<?php

namespace Tests\Feature;

use App\Models\Category;
use App\Models\Note;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Tests\TestCase;

class NotePhpUnitTest extends TestCase
{
    use RefreshDatabase;

    private User $user;

    // Minden teszt előtt lefut
    protected function setUp(): void
    {
        parent::setUp();

        $this->user = User::factory()->create();
    }

    public function test_vendeg_nem_erheti_el_a_jegyzeteket(): void
    {
        $this->getJson('/api/notes')->assertStatus(401);
    }

    public function test_az_uj_jegyzet_a_bejelentkezett_felhasznaloe_lesz(): void
    {
        $other = User::factory()->create();
        $category = Category::factory()->create();

        $response = $this->actingAs($this->user, 'sanctum')->postJson('/api/notes', [
            'category_id' => $category->id,
            'title' => 'Bevásárlás',
            'body' => 'Tej, kenyér',
            'user_id' => $other->id,
        ]);

        $response->assertStatus(201)
            ->assertJsonPath('data.user_id', $this->user->id);

        $this->assertDatabaseHas('notes', ['title' => 'Bevásárlás', 'user_id' => $this->user->id]);
    }

    public function test_a_listaban_csak_a_sajat_jegyzetek_vannak(): void
    {
        Note::factory()->count(2)->for($this->user)->create();
        Note::factory()->count(3)->create();

        $this->actingAs($this->user, 'sanctum')
            ->getJson('/api/notes')
            ->assertOk()
            ->assertJsonCount(2, 'data');
    }

    public function test_mas_jegyzetet_nem_lehet_torolni(): void
    {
        $note = Note::factory()->create();

        $this->actingAs($this->user, 'sanctum')
            ->deleteJson("/api/notes/{$note->id}")
            ->assertForbidden();

        $this->assertDatabaseHas('notes', ['id' => $note->id]);
    }

    public function test_a_sajat_jegyzet_modosithato(): void
    {
        $note = Note::factory()->for($this->user)->create(['title' => 'Régi cím']);

        $this->actingAs($this->user, 'sanctum')
            ->patchJson("/api/notes/{$note->id}", ['title' => 'Új cím'])
            ->assertOk()
            ->assertJsonPath('data.title', 'Új cím');

        $this->assertSame('Új cím', $note->fresh()->title);
    }
}
