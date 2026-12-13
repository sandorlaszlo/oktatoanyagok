<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class UpdateAvatarRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            // image: jpg, jpeg, png, bmp, gif vagy webp; dimensions: legalább 100×100 képpont
            'avatar' => ['required', 'image', 'max:1024', 'dimensions:min_width=100,min_height=100'],
        ];
    }
}
