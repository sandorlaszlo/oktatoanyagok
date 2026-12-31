import { Component, Input, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { CurrencyPipe, DatePipe, SlicePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BoardGame } from '../../models/board-game.model';
import { EveningService } from '../../services/evening.service';
import { GameService } from '../../services/game.service';
import { AuthService } from '../../services/auth.service';
import { PlayTimePipe } from '../../pipes/play-time.pipe';
import { PlayersPipe } from '../../pipes/players.pipe';
import { RatingStars } from '../rating-stars/rating-stars';
import { HighlightDirective } from '../../directives/highlight.directive';

@Component({
  // A beépített pipe-okat is importálni kell, akárcsak a sajátokat
  imports: [RouterLink, CurrencyPipe, DatePipe, SlicePipe, PlayTimePipe, PlayersPipe, RatingStars, HighlightDirective],
  selector: 'app-game-card',
  styleUrl: './game-card.css',
  templateUrl: './game-card.html',
})
export class GameCard {
  @Input({ required: true }) game!: BoardGame;

  // Ugyanazt az EveningService példányt kapjuk, mint a panel
  protected eveningService = inject(EveningService);
  private gameService = inject(GameService);
  // A módosító gombok csak bejelentkezve, a törlés csak adminnak látszik
  protected auth = inject(AuthService);

  // subscribe nélkül a kérés el sem indulna!
  protected onToggleLent(): void {
    this.gameService.toggleLent(this.game).subscribe({
      error: (err: HttpErrorResponse) => alert(this.gameService.errorMessage(err)),
    });
  }

  protected onDelete(): void {
    if (!confirm(`Biztosan törlöd: ${this.game.name}?`)) {
      return;
    }
    this.gameService.remove(this.game).subscribe({
      error: (err: HttpErrorResponse) => alert(this.gameService.errorMessage(err)),
    });
  }
}
