<x-mail::message>
# {{ $note->title }}

{{ $sharedBy->name }} shared this note with you.

{{ $note->body }}

Thanks,<br>
{{ config('app.name') }}
</x-mail::message>
