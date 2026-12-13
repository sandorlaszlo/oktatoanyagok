import { Component, Input, OnInit, computed, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { CurrencyPipe, DatePipe, LowerCasePipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { BoardGame } from '../../models/board-game.model';
import { GameApiService } from '../../services/game-api.service';
import { GameService } from '../../services/game.service';
import { EveningService } from '../../services/evening.service';
import { PlayTimePipe } from '../../pipes/play-time.pipe';
import { PlayersPipe } from '../../pipes/players.pipe';
import { RatingStars } from '../../components/rating-stars/rating-stars';

@Component({
  imports: [RouterLink, CurrencyPipe, DatePipe, LowerCasePipe, PlayTimePipe, PlayersPipe, RatingStars],
  selector: 'app-game-details-page',
  styleUrl: './game-details-page.css',
  templateUrl: './game-details-page.html',
})
export class GameDetailsPage implements OnInit {
  private api = inject(GameApiService);
  private gameService = inject(GameService);
  private router = inject(Router);
  protected eveningService = inject(EveningService);

  // A szerver válasza aszinkron érkezik: signalokban tároljuk, hogy a sablon frissüljön
  protected game = signal<BoardGame | null>(null);
  protected loading = signal(true);
  protected error = signal<string | null>(null);

  // Setter bemenet: minden id-változáskor lefut (akkor is, ha a komponens újrahasznosul),
  // és lekéri a játékot a szerverről: GET /games/3
  @Input() set id(value: string) {
    this.loading.set(true);
    this.error.set(null);
    this.api.getById(Number(value)).subscribe({
      next: (game) => {
        this.game.set(game);
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.game.set(null);
        this.error.set(this.gameService.errorMessage(err));
        this.loading.set(false);
      },
    });
  }

  // A hasonló játékokhoz a teljes lista kell
  protected similar = computed(() => {
    const game = this.game();
    if (!game) {
      return [];
    }
    return this.gameService.games().filter((g) => g.category === game.category && g.id !== game.id);
  });

  ngOnInit(): void {
    // Ha közvetlenül erre a címre érkezett (pl. könyvjelzőből), a lista még üres
    if (this.gameService.games().length === 0) {
      this.gameService.load();
    }
  }

  protected onDelete(game: BoardGame): void {
    if (!confirm(`Biztosan törlöd: ${game.name}?`)) {
      return;
    }
    // Csak a sikeres törlés UTÁN navigálunk el
    this.gameService.remove(game).subscribe({
      next: () => this.router.navigate(['/games']),
      error: (err: HttpErrorResponse) => this.error.set(this.gameService.errorMessage(err)),
    });
  }
}
