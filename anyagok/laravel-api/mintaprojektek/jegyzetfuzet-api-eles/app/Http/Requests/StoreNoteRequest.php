<?php

namespace App\Http\Requests;

use App\Models\Note;
use Illuminate\Foundation\Http\FormRequest;

class StoreNoteRequest extends FormRequest
{
    // 7. rész: a NotePolicy::create() dönt (bármely bejelentkezett felhasználó)
    public function authorize(): bool
    {
        return $this->user()->can('create', Note::class);
    }

    public function rules(): array
    {
        return [
            'category_id' => ['required', 'integer', 'exists:categories,id'],
            'title' => ['required', 'string', 'max:100'],
            'body' => ['required', 'string'],
            'is_pinned' => ['sometimes', 'boolean'],
            // Tömb: címkeazonosítók, mindegyik létező, és egy sem ismétlődhet
            'tags' => ['sometimes', 'array', 'max:5'],
            'tags.*' => ['integer', 'distinct', 'exists:tags,id'],
        ];
    }

    // Saját hibaüzenetek egy-egy szabályhoz
    public function messages(): array
    {
        return [
            'tags.max' => 'A note can have at most 5 tags.',
            'tags.*.distinct' => 'Each tag can be added only once.',
        ];
    }
}
