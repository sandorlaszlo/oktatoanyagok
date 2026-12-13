import { Injectable } from '@angular/core';
import { BoardGame } from '../models/board-game.model';

// A játékest listája (legfeljebb 5 játék).
// providedIn: 'root' miatt az egész alkalmazásban EGY példány van belőle:
// a kártya és a panel ugyanazt a listát látja, pedig nincs köztük @Input/@Output.
// Létrehozás: ng g s services/evening --type=service
@Injectable({
  providedIn: 'root',
})
export class EveningService {
  readonly maxSize = 5;

  private games: BoardGame[] = [];

  getGames(): BoardGame[] {
    return this.games;
  }

  isIn(game: BoardGame): boolean {
    return this.games.includes(game);
  }

  isFull(): boolean {
    return this.games.length >= this.maxSize;
  }

  // Az összes játékidő percben
  totalTime(): number {
    let sum = 0;
    for (const game of this.games) {
      sum += game.playTime;
    }
    return sum;
  }

  add(game: BoardGame): void {
    // Ugyanaz kétszer nem kerülhet be, és 5-nél több sem lehet
    if (this.isFull() || this.isIn(game)) {
      return;
    }
    this.games.push(game);
  }

  remove(game: BoardGame): void {
    this.games = this.games.filter((g) => g !== game);
  }
}
