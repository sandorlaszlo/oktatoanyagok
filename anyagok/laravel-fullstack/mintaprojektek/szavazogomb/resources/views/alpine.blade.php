<x-layout title="Blade + Alpine.js">
    <x-slot:head>
        <meta name="csrf-token" content="{{ csrf_token() }}">
        @vite('resources/js/alpine.js')
    </x-slot:head>

    @foreach ($ideas as $idea)
        <div class="idea" x-data="voteButton({{ $idea->id }}, {{ $idea->votes }})">
            <span>{{ $idea->title }}</span>
            <button @click="vote">▲ <span x-text="votes"></span></button>
        </div>
    @endforeach
</x-layout>
