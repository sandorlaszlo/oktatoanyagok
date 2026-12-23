{{-- Saját lapozó: $paginator az aktuális lap, $elements a kiírandó oldalszámok --}}
@if ($paginator->hasPages())
    <nav class="flex flex-wrap items-center gap-2" aria-label="Lapozás">
        @if ($paginator->onFirstPage())
            <span class="px-3 py-1 text-slate-400">← Előző</span>
        @else
            <a href="{{ $paginator->previousPageUrl() }}" rel="prev" class="px-3 py-1 text-teal-700 hover:underline">← Előző</a>
        @endif

        @foreach ($elements as $element)
            @if (is_string($element))
                <span class="px-2 text-slate-400">{{ $element }}</span>
            @else
                @foreach ($element as $page => $url)
                    <a href="{{ $url }}" @class([
                        'rounded-lg px-3 py-1',
                        'bg-teal-700 font-semibold text-white' => $page === $paginator->currentPage(),
                        'bg-white hover:bg-slate-200' => $page !== $paginator->currentPage(),
                    ])>{{ $page }}</a>
                @endforeach
            @endif
        @endforeach

        @if ($paginator->hasMorePages())
            <a href="{{ $paginator->nextPageUrl() }}" rel="next" class="px-3 py-1 text-teal-700 hover:underline">Következő →</a>
        @else
            <span class="px-3 py-1 text-slate-400">Következő →</span>
        @endif
    </nav>
@endif
