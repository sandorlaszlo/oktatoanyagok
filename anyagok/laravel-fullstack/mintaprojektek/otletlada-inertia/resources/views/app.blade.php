{{-- 11. rész: az egyetlen Blade-nézet. Ebbe kerül minden Vue-oldal. --}}
<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    @vite(['resources/css/app.css', 'resources/js/app.js'])
    <x-inertia::head />
</head>
<body class="min-h-screen bg-slate-100 text-slate-800">
    <x-inertia::app />
</body>
</html>
