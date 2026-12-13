<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreCategoryRequest;
use App\Http\Requests\UpdateCategoryRequest;
use App\Http\Resources\CategoryResource;
use App\Http\Resources\NoteResource;
use App\Models\Category;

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
    public function show(Category $category)
    {
        $category->loadCount('notes')->load('notes');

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
    public function notes(Category $category)
    {
        $notes = $category->notes()->with('tags')->latest()->paginate(10);

        return NoteResource::collection($notes);
    }
}
