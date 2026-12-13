<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class ShareNoteRequest extends FormRequest
{
    public function authorize(): bool
    {
        // Megosztani csak azt lehet, amit a felhasználó láthat
        return $this->user()->can('view', $this->route('note'));
    }

    public function rules(): array
    {
        return [
            'email' => ['required', 'email', 'max:255'],
        ];
    }
}
