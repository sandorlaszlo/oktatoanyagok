<x-layout title="Ehhez nincs jogod">
    <x-card class="text-center">
        <h1 class="text-2xl font-bold">403 – Ehhez nincs jogod</h1>
        <p class="mt-2 text-slate-500">Belépve vagy, de ezt a műveletet te nem végezheted el.</p>
        <p class="mt-4"><a href="{{ route('ideas.index') }}" class="text-teal-700 hover:underline">Az ötletek listája</a></p>
    </x-card>
</x-layout>
