<?php

namespace App\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;

class ExportReady extends Notification
{
    use Queueable;

    public function __construct(
        public string $path,
        public int $count,
    ) {}

    // Milyen csatornákon menjen ki az értesítés
    public function via(object $notifiable): array
    {
        return ['database', 'mail'];
    }

    public function toMail(object $notifiable): MailMessage
    {
        return (new MailMessage)
            ->subject('Your notes export is ready')
            ->line("{$this->count} notes were exported.")
            ->line('You can download the file in the application.');
    }

    // Ez kerül a notifications tábla data oszlopába (JSON-ként)
    public function toArray(object $notifiable): array
    {
        return [
            'type' => 'export_ready',
            'path' => $this->path,
            'count' => $this->count,
        ];
    }
}
