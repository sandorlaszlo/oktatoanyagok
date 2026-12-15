<?php

namespace App\Http\Controllers;

use App\Http\Requests\IndexNoteRequest;
use App\Http\Requests\MoveNotesRequest;
use App\Http\Requests\StoreNoteRequest;
use App\Http\Requests\UpdateNoteRequest;
use App\Http\Resources\NoteResource;
use App\Models\Category;
use App\Models\Note;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\ValidationException;

class NoteController extends Controller
{
    // GET /api/notes?category_id=2&tag=fontos&search=lista&pinned=1&sort=-created_at&per_page=10
    public function index(IndexNoteRequest $request)
    {
        $query = Note::with(['category', 'tags']);

        // 7. rész: a Policy egy rekordról dönt; a LISTÁT a lekérdezésnek kell szűrnie
        if (! $request->user()->is_admin) {
            $query->where('user_id', $request->user()->id);
        }

        // Szűrés: minden feltétel csak akkor kerül a lekérdezésbe, ha a paraméter meg van adva
        if ($request->filled('category_id')) {
            $query->where('category_id', $request->category_id);
        }

        if ($request->filled('search')) {
            $query->where('title', 'like', '%'.$request->search.'%');
        }

        if ($request->boolean('pinned')) {
            $query->where('is_pinned', true);
        }

        // Szűrés a kapcsolódó táblára: van-e ilyen nevű címkéje
        if ($request->filled('tag')) {
            $query->whereHas('tags', function ($q) use ($request) {
                $q->where('name', $request->tag);
            });
        }

        // Rendezés: a mínusz jel csökkenő sorrendet jelent
        $sort = $request->input('sort', '-created_at');
        $direction = str_starts_with($sort, '-') ? 'desc' : 'asc';
        $column = ltrim($sort, '-');
        $query->orderBy($column, $direction)->orderBy('id');

        // Lapozás: a lapozó linkekben megmaradnak a szűrők
        $notes = $query->paginate($request->integer('per_page', 15))->withQueryString();

        return NoteResource::collection($notes);
    }

    // POST /api/notes
    public function store(StoreNoteRequest $request) // authorize(): can('create', Note::class)
    {
        $data = $request->validated();
        $data['user_id'] = $request->user()->id; // 7. rész: NEM a kérésből!

        $note = DB::transaction(function () use ($data) {
            $category = Category::find($data['category_id']);
            $this->ensureCategoryHasRoom($category, 1);

            // 13. rész: szigorú módban a nem fillable 'tags' mező hibát okozna, ezért kivesszük
            $note = Note::create(Arr::except($data, 'tags'));
            // A pivot sorok: a megadott címkék
            $note->tags()->sync($data['tags'] ?? []);

            return $note;
        });

        return new NoteResource($note->load(['category', 'tags']));
    }

    // GET /api/notes/{note}
    public function show(Note $note)
    {
        Gate::authorize('view', $note);

        return new NoteResource($note->load(['category', 'tags']));
    }

    // PUT/PATCH /api/notes/{note}
    // A jogosultságot az UpdateNoteRequest::authorize() ellenőrzi
    public function update(UpdateNoteRequest $request, Note $note)
    {
        $data = $request->validated();

        DB::transaction(function () use ($data, $note) {
            // Másik kategóriába kerül? Ott is kell, hogy legyen hely
            if (isset($data['category_id']) && $data['category_id'] != $note->category_id) {
                $category = Category::find($data['category_id']);
                $this->ensureCategoryHasRoom($category, 1);
            }

            $note->update(Arr::except($data, 'tags')); // 13. rész: lásd a store()-t

            // Csak akkor nyúlunk a címkékhez, ha a kérésben szerepel a tags mező
            if (array_key_exists('tags', $data)) {
                $note->tags()->sync($data['tags']);
            }
        });

        return new NoteResource($note->load(['category', 'tags']));
    }

    // DELETE /api/notes/{note}
    public function destroy(Note $note)
    {
        Gate::authorize('delete', $note);

        // 13. rész: soft delete – a jegyzet a kukába kerül (deleted_at), a címkéi és a
        // csatolmányai megmaradnak. Véglegesen a DELETE /api/trash/{note} törli.
        $note->delete();

        return response()->noContent();
    }

    // POST /api/notes/move  { "category_id": 3, "note_ids": [5, 8, 13] }
    public function move(MoveNotesRequest $request)
    {
        $data = $request->validated();

        // Vagy mind átkerül, vagy egyik sem
        // 7. rész: csak a saját jegyzeteit helyezheti át (az admin bármelyiket)
        foreach (Note::whereIn('id', $data['note_ids'])->get() as $note) {
            Gate::authorize('update', $note);
        }

        DB::transaction(function () use ($data) {
            $category = Category::find($data['category_id']);

            // Csak azokat számoljuk, amelyek most még nem ebben a kategóriában vannak
            $moving = Note::whereIn('id', $data['note_ids'])
                ->where('category_id', '!=', $category->id)
                ->count();

            $this->ensureCategoryHasRoom($category, $moving);

            Note::whereIn('id', $data['note_ids'])->update(['category_id' => $category->id]);
        });

        $notes = Note::with(['category', 'tags'])->whereIn('id', $data['note_ids'])->get();

        return NoteResource::collection($notes);
    }

    // Közös ellenőrzés: elfér-e még $count jegyzet a kategóriában?
    private function ensureCategoryHasRoom(Category $category, int $count): void
    {
        $free = $category->max_notes - $category->notes()->count();

        if ($count > $free) {
            // 422, ugyanolyan formátumban, mint a validációs hibák
            throw ValidationException::withMessages([
                'category_id' => "The category is full (free places: {$free}).",
            ]);
        }
    }
}
