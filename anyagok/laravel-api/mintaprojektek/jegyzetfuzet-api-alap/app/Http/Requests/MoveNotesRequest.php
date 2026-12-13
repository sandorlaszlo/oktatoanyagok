<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class MoveNotesRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'category_id' => ['required', 'integer', 'exists:categories,id'],
            'note_ids' => ['required', 'array', 'min:1'],
            'note_ids.*' => ['integer', 'distinct', 'exists:notes,id'],
        ];
    }
}
