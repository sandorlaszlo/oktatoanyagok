<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class StoreAttachmentRequest extends FormRequest
{
    public function authorize(): bool
    {
        // Csatolni csak a saját (vagy adminként bármely) jegyzethez lehet
        return $this->user()->can('update', $this->route('note'));
    }

    public function rules(): array
    {
        return [
            // file: tényleg feltöltött fájl; mimes: a tartalom alapján megállapított típus;
            // max: kilobájtban (2048 KB = 2 MB)
            'file' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,txt', 'max:2048'],
        ];
    }
}
