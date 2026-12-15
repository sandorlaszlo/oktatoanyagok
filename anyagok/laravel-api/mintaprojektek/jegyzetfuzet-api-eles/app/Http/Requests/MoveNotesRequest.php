<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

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
            // 13. rész: a kukában lévő jegyzet nem helyezhető át
            'note_ids.*' => ['integer', 'distinct', Rule::exists('notes', 'id')->whereNull('deleted_at')],
        ];
    }
}
