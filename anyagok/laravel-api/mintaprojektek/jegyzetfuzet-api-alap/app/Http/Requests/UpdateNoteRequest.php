<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class UpdateNoteRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        // Ugyanazok a szabályok, de PATCH-nél csak az elküldött mezőket ellenőrzi
        return [
            'category_id' => ['sometimes', 'required', 'integer', 'exists:categories,id'],
            'title' => ['sometimes', 'required', 'string', 'max:100'],
            'body' => ['sometimes', 'required', 'string'],
            'is_pinned' => ['sometimes', 'boolean'],
            'tags' => ['sometimes', 'array', 'max:5'],
            'tags.*' => ['integer', 'distinct', 'exists:tags,id'],
        ];
    }
}
