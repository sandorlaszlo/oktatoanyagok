<x-layout title="Ötletek">
    <x-slot:heading>
        <h1 class="text-2xl font-bold">Ötletek</h1>
        <p class="text-slate-500">Eddig {{ $ideas->count() }} ötlet érkezett.</p>
    </x-slot:heading>

    <div class="space-y-4">
        @forelse ($ideas as $idea)
            <x-idea-card :idea="$idea" />
        @empty
            <x-card>Még nincs egyetlen ötlet sem.</x-card>
        @endforelse
    </div>
</x-layout>
