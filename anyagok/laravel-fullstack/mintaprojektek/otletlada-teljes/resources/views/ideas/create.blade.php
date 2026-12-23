<x-layout title="Új ötlet">
    <x-slot:heading>
        <h1 class="text-2xl font-bold">Új ötlet</h1>
    </x-slot:heading>

    <x-card>
        <form method="POST" action="{{ route('ideas.store') }}" class="space-y-4">
            @include('ideas.form')

            <x-button>Beküldés</x-button>
        </form>
    </x-card>
</x-layout>
