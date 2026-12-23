@props(['idea'])

<x-card {{ $attributes->class('flex gap-5') }}>
    {{-- 7. rész: az élő lista a szám helyére szavazógombot tesz --}}
    @isset($vote)
        <div>{{ $vote }}</div>
    @else
        <div class="w-16 shrink-0 text-center">
            <div class="text-2xl font-bold text-teal-700">{{ $idea->voters_count }}</div>
            <div class="text-xs text-slate-500">szavazat</div>
        </div>
    @endisset

    <div class="grow">
        <div class="flex flex-wrap items-center justify-between gap-2">
            <h2 class="text-lg font-semibold">
                <a href="{{ route('ideas.show', $idea) }}" class="hover:underline">{{ $idea->title }}</a>
            </h2>
            <x-status-badge :status="$idea->status" />
        </div>

        <p class="mt-1 text-slate-600">{{ Str::limit($idea->body, 90) }}</p>
        <p class="mt-2 text-sm text-slate-500">
            {{ $idea->category->name }} · {{ $idea->user->name }} · {{ $idea->comments_count }} hozzászólás
        </p>
    </div>
</x-card>
