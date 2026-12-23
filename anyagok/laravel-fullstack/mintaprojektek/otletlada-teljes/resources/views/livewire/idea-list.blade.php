<?php

use App\Models\Category;
use App\Models\Idea;
use Livewire\Attributes\Computed;
use Livewire\Attributes\Url;
use Livewire\Component;
use Livewire\WithPagination;

new class extends Component
{
    use WithPagination;

    // #[Url]: az érték a címsorban is megjelenik, ezért a szűrt lista linkje itt is elküldhető
    #[Url(except: '')]
    public string $q = '';

    #[Url(except: '')]
    public string $category = '';

    #[Url(except: 'popular')]
    public string $sort = 'popular';

    // Minden szűrőváltozás után vissza az első oldalra
    public function updated(string $property): void
    {
        if (in_array($property, ['q', 'category', 'sort'])) {
            $this->resetPage();
        }
    }

    #[Computed]
    public function ideas()
    {
        return Idea::query()
            ->with(['category', 'user'])
            ->withCount(['voters', 'comments'])
            ->withExists(['voters as has_voted' => fn ($query) => $query->whereKey(auth()->id())])
            ->filter($this->q, (int) $this->category, null, $this->sort)
            ->paginate(5);
    }

    // A böngészőből bárki meghívhatja, ezért itt is ellenőrizni kell, hogy belépett-e
    public function vote(int $ideaId)
    {
        if (! auth()->check()) {
            return $this->redirectRoute('login');
        }

        Idea::findOrFail($ideaId)->voters()->toggle(auth()->id());
        unset($this->ideas); // a gyorsítótárazott lista újraszámolása
    }
};
?>

<div>
    <div class="mb-6 flex flex-wrap items-end gap-3">
        <input type="search" wire:model.live.debounce.300ms="q" placeholder="Keresés…" aria-label="Keresés"
            class="grow rounded-lg border border-slate-300 bg-white px-3 py-2">

        <select wire:model.live="category" aria-label="Kategória" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
            <option value="">minden kategória</option>
            @foreach (Category::orderBy('name')->get() as $category)
                <option value="{{ $category->id }}">{{ $category->name }}</option>
            @endforeach
        </select>

        <select wire:model.live="sort" aria-label="Rendezés" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
            <option value="popular">népszerűség</option>
            <option value="newest">legújabb elöl</option>
            <option value="title">cím</option>
        </select>
    </div>

    <p class="mb-4 text-slate-500">
        {{ $this->ideas->total() }} találat
        <span wire:loading>· frissítés…</span>
    </p>

    <div class="space-y-4">
        @forelse ($this->ideas as $idea)
            <x-idea-card :idea="$idea" wire:key="idea-{{ $idea->id }}">
                <x-slot:vote>
                    <button wire:click="vote({{ $idea->id }})" title="Szavazás" @class([
                        'w-16 shrink-0 cursor-pointer rounded-lg py-2 text-center text-xl font-bold',
                        'bg-teal-700 text-white' => $idea->has_voted,
                        'bg-slate-100 text-teal-700 hover:bg-slate-200' => ! $idea->has_voted,
                    ])>▲ {{ $idea->voters_count }}</button>
                </x-slot:vote>
            </x-idea-card>
        @empty
            <x-card>Nincs a feltételeknek megfelelő ötlet.</x-card>
        @endforelse
    </div>

    <div class="mt-6">
        {{ $this->ideas->links('pagination.live') }}
    </div>
</div>
