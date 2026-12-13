import { Injectable } from '@angular/core';
import { BoardGame } from '../models/board-game.model';
import { GameFormModel } from '../models/game-form.model';

// Az űrlap állapota: nyitva van-e, mi van a mezőkben, és melyik játékot szerkesztjük.
// Azért service, mert a „Szerkesztés” gomb a KÁRTYÁN van, az űrlap pedig egy másik komponens.
// Létrehozás: ng g s services/game-form --type=service
@Injectable({
  providedIn: 'root',
})
export class GameFormService {
  isOpen = false;

  // null: új játékot veszünk fel; különben ezt a játékot szerkesztjük
  editing: BoardGame | null = null;

  // Az űrlap mezőihez kötött adatok (ngModel)
  data: GameFormModel = this.emptyData();

  message = '';

  openNew(): void {
    this.editing = null;
    this.data = this.emptyData();
    this.message = '';
    this.isOpen = true;
  }

  // MÁSOLATOT készítünk, hogy a „Mégse” gombra ne változzon meg az eredeti
  startEdit(game: BoardGame): void {
    this.editing = game;
    this.data = {
      name: game.name,
      category: game.category,
      minPlayers: game.minPlayers,
      maxPlayers: game.maxPlayers,
      playTime: game.playTime,
      rating: game.rating,
      tags: [...game.tags], // új tömb, nem ugyanaz!
    };
    this.message = '';
    this.isOpen = true;
  }

  close(): void {
    this.isOpen = false;
    this.editing = null;
    this.data = this.emptyData();
  }

  private emptyData(): GameFormModel {
    return { name: '', category: '', minPlayers: null, maxPlayers: null, playTime: null, rating: 3, tags: [] };
  }
}
