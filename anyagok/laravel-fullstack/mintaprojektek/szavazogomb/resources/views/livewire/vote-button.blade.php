<?php

use App\Models\Idea;
use Livewire\Component;

new class extends Component
{
    public Idea $idea;

    public function vote()
    {
        $this->idea->increment('votes');
    }
};
?>

<div class="idea">
    <span>{{ $idea->title }}</span>
    <button wire:click="vote">▲ {{ $idea->votes }}</button>
</div>
