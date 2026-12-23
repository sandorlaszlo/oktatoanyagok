<x-layout title="Blade">
    @foreach ($ideas as $idea)
        <form method="POST" action="/blade/{{ $idea->id }}/vote" class="idea">
            @csrf
            <span>{{ $idea->title }}</span>
            <button>▲ {{ $idea->votes }}</button>
        </form>
    @endforeach
</x-layout>
