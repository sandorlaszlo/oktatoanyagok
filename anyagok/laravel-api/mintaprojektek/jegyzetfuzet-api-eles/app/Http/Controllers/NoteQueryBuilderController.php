<?php

namespace App\Http\Controllers;

use App\Http\Requests\IndexNoteRequest;
use Illuminate\Support\Facades\DB;

// 5. rész: a 4. rész lista végpontja Query Builderrel, összevetéshez.
// Az igazi lista továbbra is a NoteController::index (Eloquent).
class NoteQueryBuilderController extends Controller
{
    // GET /api/notes-qb?search=lista&tag=fontos
    public function __invoke(IndexNoteRequest $request)
    {
        $search = $request->input('search');
        $tag = $request->input('tag');

        $rows = DB::table('notes')
            // JOIN után minden oszlopnév elé kell a tábla neve
            ->join('categories', 'categories.id', '=', 'notes.category_id')
            ->select('notes.id', 'notes.title', 'notes.is_pinned', 'categories.name as category_name')
            // 13. rész: a Query Builder nem tud a soft delete-ről, a kukát kézzel kell kizárni
            ->whereNull('notes.deleted_at')
            // 7. rész: itt is csak a saját jegyzetek (az admin mindet látja)
            ->when(! $request->user()->is_admin, fn ($q) => $q->where('notes.user_id', $request->user()->id))
            ->when($search, fn ($q) => $q->where('notes.title', 'like', "%{$search}%"))
            // A whereHas('tags', ...) megfelelője: allekérdezés a kapcsolótáblán át
            ->when($tag, fn ($q) => $q->whereExists(function ($sub) use ($tag) {
                $sub->select(DB::raw(1))
                    ->from('note_tag')
                    ->join('tags', 'tags.id', '=', 'note_tag.tag_id')
                    ->whereColumn('note_tag.note_id', 'notes.id')
                    ->where('tags.name', $tag);
            }))
            ->orderBy('notes.title')
            ->paginate(10)
            ->withQueryString();

        // Nincs Resource: a sorok stdClass objektumok, az is_pinned 1 / 0 marad (nincs cast)
        return response()->json($rows);
    }
}
