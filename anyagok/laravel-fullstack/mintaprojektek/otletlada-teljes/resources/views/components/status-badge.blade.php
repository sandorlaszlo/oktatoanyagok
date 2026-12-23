@props(['status'])

@php
    // Teljes osztálynevek kellenek: a Tailwind csak azt a CSS-t készíti el, amit a kódban szó szerint megtalál
    $color = match ($status->value) {
        'new' => 'bg-slate-200 text-slate-700',
        'reviewing' => 'bg-amber-100 text-amber-800',
        'planned' => 'bg-sky-100 text-sky-800',
        'done' => 'bg-emerald-100 text-emerald-800',
        'rejected' => 'bg-rose-100 text-rose-800',
    };
@endphp

<span {{ $attributes->class(['rounded-full px-3 py-1 text-sm font-medium', $color]) }}>
    {{ $status->label() }}
</span>
