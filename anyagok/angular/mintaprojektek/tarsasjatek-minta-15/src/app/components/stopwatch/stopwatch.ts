import { Component, OnDestroy, OnInit, computed, signal } from '@angular/core';

// Stopper a játékesthez. Az életciklus két végpontját mutatja:
// ngOnInit (a komponens elkészült) és ngOnDestroy (a komponens eltűnik).
@Component({
  imports: [],
  selector: 'app-stopwatch',
  styleUrl: './stopwatch.css',
  templateUrl: './stopwatch.html',
})
export class Stopwatch implements OnInit, OnDestroy {
  // Signal kell: a setInterval nem esemény a sablonban, egy sima mező
  // változását zoneless módban semmi sem venné észre
  protected seconds = signal(0);
  protected running = signal(false);

  // mm:ss formátum, pl. 03:07
  protected display = computed(() => {
    const m = Math.floor(this.seconds() / 60);
    const s = this.seconds() % 60;
    return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
  });

  private intervalId?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    console.log('Stopwatch: létrejött (ngOnInit)');
  }

  ngOnDestroy(): void {
    // Az időzítőt le kell állítani, különben a komponens eltűnése után is futna
    clearInterval(this.intervalId);
    console.log('Stopwatch: megszűnt (ngOnDestroy)');
  }

  protected start(): void {
    if (this.running()) {
      return;
    }
    this.running.set(true);
    this.intervalId = setInterval(() => this.seconds.update((s) => s + 1), 1000);
  }

  protected stop(): void {
    clearInterval(this.intervalId);
    this.running.set(false);
  }

  protected reset(): void {
    this.stop();
    this.seconds.set(0);
  }
}
