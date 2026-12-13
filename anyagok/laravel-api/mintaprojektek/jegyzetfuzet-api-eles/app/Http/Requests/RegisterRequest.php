<?php

namespace App\Http\Requests;

use Illuminate\Contracts\Validation\ValidationRule;
use Illuminate\Foundation\Http\FormRequest;

class RegisterRequest extends FormRequest
{
    /**
     * Regisztrálni bárki tud.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * Get the validation rules that apply to the request.
     * Példa: { "name": "Nagy Péter", "email": "peter@example.com", "password": "titkos123", "password_confirmation": "titkos123" }
     *
     * @return array<string, ValidationRule|array<mixed>|string>
     */
    public function rules(): array
    {
        return [
            'name' => 'required|string|max:255',
            'email' => 'required|string|email|max:255|unique:users,email',
            // confirmed: kell egy password_confirmation mező is, ugyanazzal az értékkel
            'password' => 'required|string|min:8|confirmed',
        ];
    }
}
