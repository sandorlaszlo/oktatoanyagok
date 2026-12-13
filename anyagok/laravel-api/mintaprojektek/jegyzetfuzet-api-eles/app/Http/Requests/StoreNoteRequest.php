<?php

namespace App\Http\Requests;

use App\Models\Note;
use Illuminate\Foundation\Http\FormRequest;

class StoreNoteRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user()->can('create', Note::class);
    }

    public function rules(): array
    {
        return ['category_id' => 'required|integer|exists:categories,id', 'title' => 'required|string|max:100', 'body' => 'required|string'];
    }
}
