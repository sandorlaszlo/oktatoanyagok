<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreCategoryRequest;
use App\Http\Requests\UpdateCategoryRequest;
use App\Http\Resources\CategoryResource;
use App\Http\Resources\NoteResource;
use App\Models\Category;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;

class CategoryController extends Controller
{
    // GET /api/categories
    public function index()
    {
        $categories = Category::withCount('notes')->orderBy('name')->get();

        return CategoryResource::collection($categories);
    }

    // POST /api/categories
    public function store(StoreCategoryRequest $request)
    {
        $category = Category::create($request->validated());

        return new CategoryResource($category); // 201 Created
    }

    // GET /api/categories/{category}
    // 7. rész: nyilvános útvonal; a jegyzeteket csak az admin látja
    public function show(Request $request, Category $category)
    {
        $category->loadCount('notes');

        // Ha a kérésben van érvényes token, a felhasználót adja vissza, különben null-t
        $user = $request->user('sanctum');

        if ($user && $user->is_admin) {
            $category->load('notes'); // a Resource whenLoaded() miatt csak ekkor jelenik meg
        }

        return new CategoryResource($category);
    }

    // PUT/PATCH /api/categories/{category}
    public function update(UpdateCategoryRequest $request, Category $category)
    {
        $category->update($request->validated());

        return new CategoryResource($category->loadCount('notes'));
    }

    // DELETE /api/categories/{category}
    public function destroy(Category $category)
    {
        Gate::authorize('delete', $category); // 7. rész: csak az admin

        // Ha van benne jegyzet, 409 Conflict (különben az adatbázis dobna 500-as hibát)
        if ($category->notes()->exists()) {
            return response()->json([
                'message' => 'The category cannot be deleted because it has notes.',
            ], 409);
        }

        $category->delete();

        return response()->noContent(); // 204
    }

    // GET /api/categories/{category}/notes
    // 7. rész: bejelentkezés kell, és itt is csak a saját jegyzetek jelennek meg
    public function notes(Request $request, Category $category)
    {
        $query = $category->notes()->with('tags')->latest();

        if (! $request->user()->is_admin) {
            $query->where('user_id', $request->user()->id);
        }

        $notes = $query->paginate(10);

        return NoteResource::collection($notes);
    }
}
