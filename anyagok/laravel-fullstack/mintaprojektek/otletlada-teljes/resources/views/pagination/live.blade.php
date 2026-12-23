{{-- Lapozó Livewire-komponenshez: linkek helyett gombok, amelyek a komponens metódusait hívják --}}
<div>
    @if ($paginator->hasPages())
        <nav class="flex flex-wrap items-center gap-2" aria-label="Lapozás">
            @foreach ($elements as $element)
                @if (is_string($element))
                    <span class="px-2 text-slate-400">{{ $element }}</span>
                @else
                    @foreach ($element as $page => $url)
                        <button type="button" wire:key="page-{{ $page }}" wire:click="gotoPage({{ $page }})" @class([
                            'cursor-pointer rounded-lg px-3 py-1',
                            'bg-teal-700 font-semibold text-white' => $page === $paginator->currentPage(),
                            'bg-white hover:bg-slate-200' => $page !== $paginator->currentPage(),
                        ])>{{ $page }}</button>
                    @endforeach
                @endif
            @endforeach
        </nav>
    @endif
</div>
