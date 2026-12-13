<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreCategoryRequest;
use App\Http\Resources\CategoryResource;
use App\Models\Category;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Gate;

class CategoryController extends Controller
{
    public function index()
    {
        // 13. rész: a kategórialista ritkán változik, ezért 60 másodpercig
        // a gyorsítótárból jön (a jegyzetek száma ennyit késhet)
        $categories = Cache::remember('categories.index', 60, function () {
            return Category::withCount('notes')->orderBy('name')->get();
        });

        return CategoryResource::collection($categories);
    }

    public function show(Request $request, Category $category)
    {
        $category->loadCount('notes');
        $user = $request->user('sanctum');
        if ($user && $user->is_admin) {
            $category->load('notes');
        }

        return new CategoryResource($category);
    }

    public function store(StoreCategoryRequest $request)
    {
        $category = Category::create($request->validated());

        // Új kategória: a tárolt lista elavult, töröljük
        Cache::forget('categories.index');

        return new CategoryResource($category);
    }

    public function destroy(Category $category)
    {
        Gate::authorize('delete', $category);

        // 13. rész: a kukában lévő jegyzetek is hivatkoznak a kategóriára
        if ($category->notes()->withTrashed()->exists()) {
            return response()->json(['message' => 'The category cannot be deleted because it has notes.'], 409);
        }

        $category->delete();
        Cache::forget('categories.index');

        return response()->noContent();
    }
}
