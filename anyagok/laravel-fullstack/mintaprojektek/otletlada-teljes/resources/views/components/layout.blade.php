@props(['title' => null])

<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>{{ $title ? $title.' – ' : '' }}{{ config('app.name') }}</title>

    @vite(['resources/css/app.css', 'resources/js/app.js'])
    @livewireStyles
</head>
<body class="min-h-screen bg-slate-100 text-slate-800">
    <header class="bg-white shadow-sm">
        <nav class="mx-auto flex max-w-4xl flex-wrap items-center gap-x-6 gap-y-2 px-4 py-3">
            <a href="{{ route('ideas.index') }}" class="text-lg font-bold text-teal-700">Ötletláda</a>
            <x-nav-link route="ideas.index">Ötletek</x-nav-link>
            <x-nav-link route="ideas.live">Élő lista</x-nav-link>
            @auth
                <x-nav-link route="ideas.create">Új ötlet</x-nav-link>
            @endauth
            <x-nav-link route="about">Mi ez?</x-nav-link>

            <div class="ml-auto flex items-center gap-4">
                @auth
                    <span class="text-slate-500">{{ auth()->user()->name }}</span>
                    <form method="POST" action="{{ route('logout') }}">
                        @csrf
                        <button class="cursor-pointer text-teal-700 hover:underline">Kilépés</button>
                    </form>
                @else
                    <x-nav-link route="login">Belépés</x-nav-link>
                    <x-nav-link route="register">Regisztráció</x-nav-link>
                @endauth
            </div>
        </nav>
    </header>

    <main class="mx-auto max-w-4xl px-4 py-8">
        <x-flash />

        @isset($heading)
            <div class="mb-6">{{ $heading }}</div>
        @endisset

        {{ $slot }}
    </main>

    {{-- 7. rész: a Livewire JavaScriptje, benne az Alpine.js-szel; ezért minden oldalon kell --}}
    @livewireScripts
</body>
</html>
