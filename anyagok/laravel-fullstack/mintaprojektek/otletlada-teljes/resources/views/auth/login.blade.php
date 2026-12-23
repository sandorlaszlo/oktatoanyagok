<x-layout title="Belépés">
    <x-slot:heading>
        <h1 class="text-2xl font-bold">Belépés</h1>
    </x-slot:heading>

    <x-card>
        <form method="POST" action="{{ route('login') }}" class="space-y-4">
            @csrf

            <x-field name="email" label="E-mail-cím">
                <input type="email" name="email" id="email" value="{{ old('email') }}" autocomplete="username"
                    class="w-full rounded-lg border border-slate-300 px-3 py-2">
            </x-field>

            <x-field name="password" label="Jelszó">
                <input type="password" name="password" id="password" autocomplete="current-password"
                    class="w-full rounded-lg border border-slate-300 px-3 py-2">
            </x-field>

            <label class="flex items-center gap-2">
                <input type="checkbox" name="remember" value="1"> Maradjak belépve
            </label>

            <x-button>Belépés</x-button>
        </form>
    </x-card>
</x-layout>
