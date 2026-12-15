<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreTagRequest;
use App\Http\Resources\TagResource;
use App\Models\Tag;

class TagController extends Controller
{
    // GET /api/tags
    public function index()
    {
        return TagResource::collection(Tag::withCount('notes')->orderBy('name')->get());
    }

    // POST /api/tags
    public function store(StoreTagRequest $request)
    {
        return new TagResource(Tag::create($request->validated()));
    }
}
