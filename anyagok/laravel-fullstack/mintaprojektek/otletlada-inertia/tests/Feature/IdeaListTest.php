<?php

use App\Models\Category;
use App\Models\Idea;
use Illuminate\Support\Facades\DB;
use Inertia\Testing\AssertableInertia as Assert;

// A lista címei a megadott kereséssel
function titles(string $query): array
{
    return array_column(test()->get("/ideas?$query")->inertiaProps('ideas.data'), 'title');
}

test('keresés, szűrés és rendezés', function () {
    $food = Category::factory()->create(['name' => 'Étkezés']);
    Idea::factory()->create(['title' => 'Gyorsabb wifi', 'body' => 'Lassú az internet.', 'status' => 'new', 'created_at' => now()->subDay()]);
    Idea::factory()->for($food)->create(['title' => 'Almás pite', 'body' => 'Legyen a büfében.', 'status' => 'done', 'created_at' => now()]);

    expect(titles('q=wifi'))->toBe(['Gyorsabb wifi'])
        ->and(titles("category={$food->id}"))->toBe(['Almás pite'])
        ->and(titles('status=new'))->toBe(['Gyorsabb wifi'])
        ->and(titles('status=nincs-ilyen'))->toHaveCount(2)
        ->and(titles('sort=title'))->toBe(['Almás pite', 'Gyorsabb wifi'])
        ->and(titles('sort=newest'))->toBe(['Almás pite', 'Gyorsabb wifi'])
        ->and(titles('q=xyz'))->toBe([]);
});

test('lapozáskor a szűrők a linkekben maradnak', function () {
    Idea::factory()->count(7)->create(['status' => 'new']);

    $this->get('/ideas?status=new')->assertInertia(fn (Assert $page) => $page
        ->has('ideas.data', 5)
        ->where('ideas.meta.total', 7)
        ->where('filters.status', 'new')
        ->where('ideas.links.next', url('/ideas?status=new&page=2'))
    );
});

test('az összesítés késve érkezik, és ahhoz a lista nem fut le újra', function () {
    Idea::factory()->count(2)->create(['status' => 'new']);
    Idea::factory()->create(['status' => 'done']);

    $this->get('/ideas')->assertInertia(fn (Assert $page) => $page
        ->missing('stats')
        ->loadDeferredProps(fn (Assert $reload) => $reload
            ->where('stats', ['done' => 1, 'new' => 2])
            ->missing('ideas')
        )
    );
});

test('részleges újratöltésnél csak a kért prop készül el', function () {
    Idea::factory()->create();

    $this->get('/ideas')->assertInertia(function (Assert $page) {
        DB::enableQueryLog();
        $page->reloadOnly('categories', fn (Assert $reload) => $reload->has('categories')->missing('ideas'));

        expect(DB::getQueryLog())->toHaveCount(1); // csak a kategóriák lekérdezése
    });
});
