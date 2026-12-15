<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

class UpdateCategoryRequest extends FormRequest
{
    // 7. rész: csak az admin (CategoryPolicy)
    public function authorize(): bool
    {
        return $this->user()->can('update', $this->route('category'));
    }

    public function rules(): array
    {
        return [
            // sometimes: csak akkor ellenőrzi, ha a mező szerepel a kérésben (PATCH)
            // A saját nevét megtarthatja: az egyediség-vizsgálat kihagyja ezt a rekordot
            'name' => ['sometimes', 'required', 'string', 'max:50',
                Rule::unique('categories', 'name')->ignore($this->route('category'))],
            'max_notes' => ['sometimes', 'integer', 'min:1', 'max:100'],
        ];
    }
}
