<x-layout title="Regisztráció">
    <x-slot:heading>
        <h1 class="text-2xl font-bold">Regisztráció</h1>
    </x-slot:heading>

    <x-card>
        <form method="POST" action="{{ route('register') }}" class="space-y-4">
            @csrf

            <x-field name="name" label="Név">
                <input type="text" name="name" id="name" value="{{ old('name') }}" autocomplete="name"
                    class="w-full rounded-lg border border-slate-300 px-3 py-2">
            </x-field>

            <x-field name="email" label="E-mail-cím">
                <input type="email" name="email" id="email" value="{{ old('email') }}" autocomplete="username"
                    class="w-full rounded-lg border border-slate-300 px-3 py-2">
            </x-field>

            <x-field name="password" label="Jelszó (legalább 8 karakter)">
                <input type="password" name="password" id="password" autocomplete="new-password"
                    class="w-full rounded-lg border border-slate-300 px-3 py-2">
            </x-field>

            <x-field name="password_confirmation" label="Jelszó még egyszer">
                <input type="password" name="password_confirmation" id="password_confirmation" autocomplete="new-password"
                    class="w-full rounded-lg border border-slate-300 px-3 py-2">
            </x-field>

            <x-button>Regisztráció</x-button>
        </form>
    </x-card>
</x-layout>
