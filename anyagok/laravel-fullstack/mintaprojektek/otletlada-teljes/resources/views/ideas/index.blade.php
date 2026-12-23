<x-layout title="Ötletek">
    <x-slot:heading>
        <h1 class="text-2xl font-bold">Ötletek</h1>
        <p class="text-slate-500">{{ $ideas->total() }} találat</p>
    </x-slot:heading>

    @include('ideas.filters')

    <div class="space-y-4">
        @forelse ($ideas as $idea)
            <x-idea-card :idea="$idea" />
        @empty
            <x-card>Nincs a feltételeknek megfelelő ötlet.</x-card>
        @endforelse
    </div>

    <div class="mt-6">
        {{ $ideas->links('pagination.links') }}
    </div>
</x-layout>
