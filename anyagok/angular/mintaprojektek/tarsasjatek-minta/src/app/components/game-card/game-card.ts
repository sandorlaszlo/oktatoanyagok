import { ChangeDetectionStrategy, Component, Input, inject } from '@angular/core';
import { BoardGame } from '../../models/board-game.model';
import { EveningService } from '../../services/evening.service';
import { GameService } from '../../services/game.service';
import { GameFormService } from '../../services/game-form.service';

@Component({
  imports: [],
  selector: 'app-game-card',
  styleUrl: './game-card.css',
  // A gombok a játékest állapotától függenek (benne van-e, tele van-e), ami a panelről
  // vagy egy MÁSIK kártyáról is változhat. OnPush mellett ezt nem venné észre.
  changeDetection: ChangeDetectionStrategy.Eager,
  templateUrl: './game-card.html',
})
export class GameCard {
  @Input({ required: true }) game!: BoardGame;

  // Ugyanazt az EveningService példányt kapjuk, mint a panel
  protected eveningService = inject(EveningService);
  private gameService = inject(GameService);
  private formService = inject(GameFormService);

  protected stars(): string {
    return '★'.repeat(this.game.rating) + '☆'.repeat(5 - this.game.rating);
  }

  protected onToggleLent(): void {
    this.gameService.toggleLent(this.game);
  }

  protected onEdit(): void {
    // Az űrlap a service-ből veszi az adatokat, ezért elég ennyi
    this.formService.startEdit(this.game);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  protected onDelete(): void {
    if (!confirm(`Biztosan törlöd: ${this.game.name}?`)) {
      return;
    }
    // Ha éppen ezt szerkesztjük, az űrlapot is bezárjuk
    if (this.formService.editing === this.game) {
      this.formService.close();
    }
    this.gameService.remove(this.game);
  }
}
