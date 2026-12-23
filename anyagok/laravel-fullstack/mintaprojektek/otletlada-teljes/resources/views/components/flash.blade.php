@if (session('success'))
    <p class="mb-6 rounded-lg bg-emerald-100 px-4 py-3 text-emerald-800">{{ session('success') }}</p>
@endif

@if (session('error'))
    <p class="mb-6 rounded-lg bg-rose-100 px-4 py-3 text-rose-800">{{ session('error') }}</p>
@endif
