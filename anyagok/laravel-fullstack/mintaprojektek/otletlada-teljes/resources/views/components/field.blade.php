@props(['name', 'label'])

<div>
    <label for="{{ $name }}" class="mb-1 block font-medium">{{ $label }}</label>

    {{ $slot }}

    @error($name)
        <p class="mt-1 text-sm text-rose-700">{{ $message }}</p>
    @enderror
</div>
