<?php

namespace App\Http\Controllers;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Gate;

// 5. rész: statisztika Query Builderrel. Itt csak számok kellenek, modell nem.
class StatsController extends Controller
{
    // GET /api/stats
    public function __invoke()
    {
        // 7. rész: az összesítés minden felhasználó adatából készül, ezért csak az admin láthatja.
        // A 'view-stats' szabály az AppServiceProviderben van (Gate::define, Policy nélkül).
        Gate::authorize('view-stats');

        // Egy-egy szám: count, avg (ugyanez Eloquenttel is menne: Note::count())
        $totals = [
            'categories' => DB::table('categories')->count(),
            // 13. rész: a Query Builder nem tud a soft delete-ről, a kukát kézzel kell kizárni
            'notes' => DB::table('notes')->whereNull('deleted_at')->count(),
            'pinned_notes' => DB::table('notes')->whereNull('deleted_at')->where('is_pinned', true)->count(),
            'tags' => DB::table('tags')->count(),
            'avg_max_notes' => round((float) DB::table('categories')->avg('max_notes'), 1),
        ];

        // Kategóriánként a jegyzetek száma: LEFT JOIN, hogy az üres kategória is 0-val szerepeljen
        $perCategory = DB::table('categories')
            // A kukás jegyzeteket a JOIN feltételébe tesszük: így az üres kategória sem esik ki
            ->leftJoin('notes', function ($join) {
                $join->on('notes.category_id', '=', 'categories.id')
                    ->whereNull('notes.deleted_at');
            })
            ->select('categories.id', 'categories.name', 'categories.max_notes')
            ->selectRaw('count(notes.id) as notes_count')
            ->groupBy('categories.id', 'categories.name', 'categories.max_notes')
            ->orderByDesc('notes_count')
            ->orderBy('categories.name')
            ->get();

        // A népszerű címkék: amelyek legalább 2 jegyzeten szerepelnek (having a csoportosítás után szűr)
        $popularTags = DB::table('note_tag')
            ->join('tags', 'tags.id', '=', 'note_tag.tag_id')
            ->join('notes', 'notes.id', '=', 'note_tag.note_id')
            ->whereNull('notes.deleted_at')
            ->select('tags.name', DB::raw('count(*) as db'))
            ->groupBy('tags.name')
            ->having('db', '>=', 2)
            ->orderByDesc('db')
            ->get();

        return response()->json([
            'data' => [
                'totals' => $totals,
                'notes_per_category' => $perCategory,
                'popular_tags' => $popularTags,
            ],
        ]);
    }
}
