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

        <div class="mt-4 flex flex-wrap items-center gap-4 border-t border-slate-200 pt-4">
            <span class="font-semibold text-teal-700">{{ $idea->voters_count }} szavazat</span>

            @auth
                <form method="POST" action="{{ route('ideas.vote', $idea) }}">
                    @csrf
                    <x-button :variant="$hasVoted ? 'secondary' : 'primary'">
                        {{ $hasVoted ? 'Szavazat visszavonása' : 'Szavazok rá' }}
                    </x-button>
                </form>
            @else
                <a href="{{ route('login') }}" class="text-teal-700 hover:underline">A szavazáshoz lépj be</a>
            @endauth

            @can('update', $idea)
                <a href="{{ route('ideas.edit', $idea) }}" class="text-teal-700 hover:underline">Módosítás</a>
            @endcan

            @can('delete', $idea)
                {{-- 7. rész: megerősítés Alpine.js-szel, a böngésző confirm() ablaka helyett --}}
                <div x-data="{ sure: false }" class="flex items-center gap-3">
                    <x-button type="button" variant="danger" x-show="! sure" @click="sure = true">Törlés</x-button>

                    <form method="POST" action="{{ route('ideas.destroy', $idea) }}" x-show="sure" x-cloak class="flex items-center gap-3">
                        @csrf
                        @method('DELETE')
                        <span>Biztosan törlöd?</span>
                        <x-button variant="danger">Igen</x-button>
                        <x-button type="button" variant="secondary" @click="sure = false">Mégse</x-button>
                    </form>
                </div>
            @endcan
        </div>

        @can('changeStatus', $idea)
            <form method="POST" action="{{ route('ideas.status', $idea) }}" class="mt-4 flex items-center gap-3">
                @csrf
                @method('PATCH')
                <label for="status">Állapot:</label>
                <select name="status" id="status" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
                    @foreach (App\Enums\IdeaStatus::cases() as $status)
                        <option value="{{ $status->value }}" @selected($idea->status === $status)>{{ $status->label() }}</option>
                    @endforeach
                </select>
                <x-button variant="secondary">Mentés</x-button>
            </form>
        @endcan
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

    @auth
        <form method="POST" action="{{ route('ideas.comments.store', $idea) }}" class="mt-6 space-y-3">
            @csrf
            <x-field name="comment" label="Hozzászólás">
                <textarea name="comment" id="comment" rows="3"
                    class="w-full rounded-lg border border-slate-300 bg-white px-3 py-2">{{ old('comment') }}</textarea>
            </x-field>
            <x-button>Elküldöm</x-button>
        </form>
    @endauth
</x-layout>
