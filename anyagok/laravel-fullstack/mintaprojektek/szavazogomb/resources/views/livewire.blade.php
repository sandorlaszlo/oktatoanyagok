<x-layout title="Livewire">
    @foreach ($ideas as $idea)
        <livewire:vote-button :idea="$idea" :key="$idea->id" />
    @endforeach
</x-layout>
