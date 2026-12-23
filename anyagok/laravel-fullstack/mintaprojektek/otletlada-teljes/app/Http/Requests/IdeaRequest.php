<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

// Az új ötlet és a módosítás űrlapja ugyanazokat a mezőket küldi, ezért közös osztályt kaptak
class IdeaRequest extends FormRequest
{
    public function rules(): array
    {
        return [
            'title' => ['required', 'string', 'min:5', 'max:100'],
            'category_id' => ['required', 'integer', 'exists:categories,id'],
            'body' => ['required', 'string', 'min:10', 'max:2000'],
        ];
    }
}
