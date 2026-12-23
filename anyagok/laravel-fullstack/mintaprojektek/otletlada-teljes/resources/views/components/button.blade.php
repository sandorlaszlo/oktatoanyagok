@props(['variant' => 'primary'])

@php
    $color = match ($variant) {
        'primary' => 'bg-teal-700 text-white hover:bg-teal-800',
        'secondary' => 'bg-slate-200 text-slate-800 hover:bg-slate-300',
        'danger' => 'bg-rose-100 text-rose-800 hover:bg-rose-200',
    };
@endphp

<button {{ $attributes->class(['cursor-pointer rounded-lg px-4 py-2 font-medium', $color]) }}>
    {{ $slot }}
</button>
