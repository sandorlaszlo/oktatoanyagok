<x-layout :title="$idea->title">
    <p class="mb-4">
        <a href="{{ route('ideas.index') }}" class="text-teal-700 hover:underline">← Vissza a listához</a>
    </p>

    <x-card>
        <div class="flex items-start justify-between gap-4">
            <h1 class="text-2xl font-bold">{{ $idea->title }}</h1>
            <x-status-badge :status="$idea->status" class="shrink-0" />
        </div>

        <p class="mt-1 text-sm text-slate-500">
            {{ $idea->category->name }} · {{ $idea->user->name }} · {{ $idea->created_at->translatedFormat('Y. F j.') }}
        </p>

        <p class="mt-4">{{ $idea->body }}</p>

        <p class="mt-4 font-semibold text-teal-700">{{ $idea->voters_count }} szavazat</p>
    </x-card>

    <h2 class="mt-8 mb-3 text-xl font-bold">Hozzászólások</h2>

    <div class="space-y-3">
        @forelse ($idea->comments as $comment)
            <x-card>
                <p>{{ $comment->body }}</p>
                <p class="mt-1 text-sm text-slate-500">
                    {{ $loop->iteration }}. · {{ $comment->user->name }}, {{ $comment->created_at->diffForHumans() }}
                </p>
            </x-card>
        @empty
            <p class="text-slate-500">Még senki nem szólt hozzá.</p>
        @endforelse
    </div>
</x-layout>
