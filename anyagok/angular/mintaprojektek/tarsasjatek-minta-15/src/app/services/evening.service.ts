import { Injectable, computed, inject, signal } from '@angular/core';
import { BoardGame } from '../models/board-game.model';
import { GameService } from './game.service';

// A játékest csak az id-ket tárolja. A játékokat a GameService friss listájából keresi ki,
// így egy módosított játék új adatai (pl. új név) itt is azonnal megjelennek,
// a törölt játék pedig magától eltűnik.
@Injectable({
  providedIn: 'root',
})
export class EveningService {
  readonly maxSize = 5;

  private gameService = inject(GameService);
  private ids = signal<number[]>([]);

  private games = computed(() => {
    const all = this.gameService.games();
    const result: BoardGame[] = [];
    for (const id of this.ids()) {
      const game = all.find((g) => g.id === id);
      if (game) {
        result.push(game);
      }
    }
    return result;
  });

  readonly isFull = computed(() => this.games().length >= this.maxSize);

  readonly totalTime = computed(() => this.games().reduce((sum, game) => sum + game.playTime, 0));

  getGames(): BoardGame[] {
    return this.games();
  }

  isIn(game: BoardGame): boolean {
    return this.ids().includes(game.id);
  }

  add(game: BoardGame): void {
    if (this.isFull() || this.isIn(game)) {
      return;
    }
    this.ids.update((ids) => [...ids, game.id]);
  }

  remove(game: BoardGame): void {
    this.ids.update((ids) => ids.filter((id) => id !== game.id));
  }
}
