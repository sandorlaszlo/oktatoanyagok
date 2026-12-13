<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class IndexNoteRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        // A szűrőparamétereket is validáljuk: mind elhagyható
        return [
            'category_id' => ['sometimes', 'integer'],
            'search' => ['sometimes', 'string', 'max:100'],
            'tag' => ['sometimes', 'string', 'max:30'],
            'pinned' => ['sometimes', 'boolean'],
            'sort' => ['sometimes', 'in:title,-title,created_at,-created_at,id,-id'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:100'],
        ];
    }
}
