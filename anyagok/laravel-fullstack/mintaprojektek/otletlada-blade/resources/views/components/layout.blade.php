@props(['title' => null])

<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>{{ $title ? $title.' – ' : '' }}{{ config('app.name') }}</title>

    @vite(['resources/css/app.css', 'resources/js/app.js'])
</head>
<body class="min-h-screen bg-slate-100 text-slate-800">
    <header class="bg-white shadow-sm">
        <nav class="mx-auto flex max-w-4xl items-center gap-6 px-4 py-3">
            <a href="{{ route('ideas.index') }}" class="text-lg font-bold text-teal-700">Ötletláda</a>
            <x-nav-link route="ideas.index">Ötletek</x-nav-link>
            <x-nav-link route="about">Mi ez?</x-nav-link>
        </nav>
    </header>

    <main class="mx-auto max-w-4xl px-4 py-8">
        @isset($heading)
            <div class="mb-6">{{ $heading }}</div>
        @endisset

        {{ $slot }}
    </main>
</body>
</html>
