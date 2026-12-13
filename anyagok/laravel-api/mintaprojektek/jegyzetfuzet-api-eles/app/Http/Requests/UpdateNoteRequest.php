<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class UpdateNoteRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user()->can('update', $this->route('note'));
    }

    public function rules(): array
    {
        return ['category_id' => 'sometimes|required|integer|exists:categories,id', 'title' => 'sometimes|required|string|max:100', 'body' => 'sometimes|required|string'];
    }
}
