{{-- GET űrlap: a mezők a címsorba kerülnek, ezért a szűrt lista linkje elküldhető --}}
<form method="GET" action="{{ route('ideas.index') }}" class="mb-6 flex flex-wrap items-end gap-3">
    <div class="grow">
        <label for="q" class="mb-1 block text-sm text-slate-500">Keresés</label>
        <input type="search" name="q" id="q" value="{{ request('q') }}"
            class="w-full rounded-lg border border-slate-300 bg-white px-3 py-2">
    </div>

    <div>
        <label for="category" class="mb-1 block text-sm text-slate-500">Kategória</label>
        <select name="category" id="category" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
            <option value="">mind</option>
            @foreach ($categories as $category)
                <option value="{{ $category->id }}" @selected(request('category') == $category->id)>{{ $category->name }}</option>
            @endforeach
        </select>
    </div>

    <div>
        <label for="status" class="mb-1 block text-sm text-slate-500">Állapot</label>
        <select name="status" id="status" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
            <option value="">mind</option>
            @foreach (App\Enums\IdeaStatus::cases() as $status)
                <option value="{{ $status->value }}" @selected(request('status') === $status->value)>{{ $status->label() }}</option>
            @endforeach
        </select>
    </div>

    <div>
        <label for="sort" class="mb-1 block text-sm text-slate-500">Rendezés</label>
        <select name="sort" id="sort" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
            @foreach (['popular' => 'népszerűség', 'newest' => 'legújabb elöl', 'title' => 'cím'] as $value => $label)
                <option value="{{ $value }}" @selected(request('sort') === $value)>{{ $label }}</option>
            @endforeach
        </select>
    </div>

    <x-button>Szűrés</x-button>
    <a href="{{ route('ideas.index') }}" class="py-2 text-teal-700 hover:underline">Törlés</a>
</form>
