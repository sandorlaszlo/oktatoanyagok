{{-- Közös mezők az új ötlethez és a módosításhoz --}}
@csrf

<x-field name="title" label="Cím">
    <input type="text" name="title" id="title" value="{{ old('title', $idea->title) }}"
        class="w-full rounded-lg border border-slate-300 px-3 py-2">
</x-field>

<x-field name="category_id" label="Kategória">
    <select name="category_id" id="category_id" class="w-full rounded-lg border border-slate-300 px-3 py-2">
        <option value="">Válassz…</option>
        @foreach ($categories as $category)
            <option value="{{ $category->id }}" @selected(old('category_id', $idea->category_id) == $category->id)>
                {{ $category->name }}
            </option>
        @endforeach
    </select>
</x-field>

<x-field name="body" label="Leírás">
    {{-- 7. rész: élő karakterszámláló Alpine.js-szel; az x-data-ban a szerverről jövő szöveg a kezdőérték --}}
    <div x-data="{ text: @js(old('body', $idea->body) ?? '') }">
        <textarea name="body" id="body" rows="5" x-model="text"
            class="w-full rounded-lg border border-slate-300 px-3 py-2">{{ old('body', $idea->body) }}</textarea>
        <p class="text-sm" :class="text.length > 2000 ? 'text-rose-700' : 'text-slate-500'">
            <span x-text="text.length"></span> / 2000 karakter
        </p>
    </div>
</x-field>
