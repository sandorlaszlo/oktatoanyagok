<?php

namespace App\Jobs;

use App\Models\User;
use App\Notifications\ExportReady;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Queue\Queueable;
use Illuminate\Support\Facades\Storage;

class ExportNotesJob implements ShouldQueue
{
    use Queueable;

    // Hányszor próbálja újra hiba esetén, és mennyit várjon két próbálkozás között (mp)
    public int $tries = 3;

    public int $backoff = 60;

    public function __construct(public User $user) {}

    public function handle(): void
    {
        $lines = ['id,title,category,created_at'];

        // cursor(): soronként tölti be a jegyzeteket, nem egyszerre az összeset
        foreach ($this->user->notes()->with('category')->orderBy('id')->cursor() as $note) {
            $lines[] = implode(',', [
                $note->id,
                '"'.str_replace('"', '""', $note->title).'"',
                '"'.str_replace('"', '""', $note->category?->name ?? '').'"',
                $note->created_at->toDateTimeString(),
            ]);
        }

        $path = "exports/{$this->user->id}/notes-".now()->format('Ymd-His').'.csv';
        Storage::put($path, implode("\n", $lines)."\n");

        // Értesítés: adatbázisba (az API-n lekérdezhető) és e-mailben
        $this->user->notify(new ExportReady($path, count($lines) - 1));
    }
}
