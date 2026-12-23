@props(['title'])

<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>{{ $title }}</title>
    <link rel="stylesheet" href="/style.css">
    {{ $head ?? '' }}
</head>
<body>
    <nav>
        <a href="/blade">Blade</a>
        <a href="/alpine">Alpine.js</a>
        <a href="/livewire">Livewire</a>
        <a href="/inertia">Inertia + Vue</a>
        <a href="http://localhost:5174">REST API + külön frontend</a>
    </nav>
    <h1>{{ $title }}</h1>
    {{ $slot }}
</body>
</html>
