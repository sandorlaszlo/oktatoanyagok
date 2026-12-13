<?php

namespace App\Console\Commands;

use Illuminate\Console\Attributes\Description;
use Illuminate\Console\Attributes\Signature;
use Illuminate\Console\Command;
use Illuminate\Support\Facades\Storage;

#[Signature('notes:prune-exports {--days=7 : Delete files older than this many days}')]
#[Description('Delete exported CSV files older than the given number of days')]
class PruneExports extends Command
{
    public function handle(): int
    {
        $limit = now()->subDays((int) $this->option('days'))->getTimestamp();
        $deleted = 0;

        foreach (Storage::allFiles('exports') as $file) {
            if (Storage::lastModified($file) < $limit) {
                Storage::delete($file);
                $deleted++;
            }
        }

        $this->info("Deleted {$deleted} export file(s).");

        return self::SUCCESS;
    }
}
