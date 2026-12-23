<x-layout title="Ötlet módosítása">
    <x-slot:heading>
        <h1 class="text-2xl font-bold">Ötlet módosítása</h1>
    </x-slot:heading>

    <x-card>
        <form method="POST" action="{{ route('ideas.update', $idea) }}" class="space-y-4">
            @method('PUT')
            @include('ideas.form')

            <x-button>Mentés</x-button>
        </form>
    </x-card>
</x-layout>
