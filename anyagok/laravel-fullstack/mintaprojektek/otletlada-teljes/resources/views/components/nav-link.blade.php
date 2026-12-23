@props(['route'])

<a href="{{ route($route) }}"
    @class([
        'py-1 hover:text-teal-700',
        'border-b-2 border-teal-600 font-semibold' => request()->routeIs($route),
        'text-slate-500' => ! request()->routeIs($route),
    ])>
    {{ $slot }}
</a>
