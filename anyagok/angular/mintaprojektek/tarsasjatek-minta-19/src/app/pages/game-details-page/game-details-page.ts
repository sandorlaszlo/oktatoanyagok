import { Component, computed, inject, input, numberAttribute } from '@angular/core';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { CurrencyPipe, DatePipe, LowerCasePipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { BoardGame } from '../../models/board-game.model';
import { API_URL } from '../../api.config';
import { unwrap } from '../../models/api-response.model';
import { GameService } from '../../services/game.service';
import { EveningService } from '../../services/evening.service';
import { AuthService } from '../../services/auth.service';
import { PlayTimePipe } from '../../pipes/play-time.pipe';
import { PlayersPipe } from '../../pipes/players.pipe';
import { RatingStars } from '../../components/rating-stars/rating-stars';

@Component({
  imports: [RouterLink, CurrencyPipe, DatePipe, LowerCasePipe, PlayTimePipe, PlayersPipe, RatingStars],
  selector: 'app-game-details-page',
  styleUrl: './game-details-page.css',
  templateUrl: './game-details-page.html',
})
export class GameDetailsPage {
  private gameService = inject(GameService);
  private router = inject(Router);
  protected eveningService = inject(EveningService);
  protected auth = inject(AuthService);

  // Az útvonal paramétere signal bemenetként (withComponentInputBinding).
  // A címben szöveg van ('3'), a numberAttribute számmá alakítja.
  readonly id = input.required({ transform: numberAttribute });

  // GET /api/games/3. Az URL-függvény signalt olvas (id): ha az id változik,
  // új kérés indul, a még futó régi kérés pedig megszakad.
  protected gameResource = httpResource(() => `${API_URL}/games/${this.id()}`, {
    parse: unwrap<BoardGame>,
  });

  // Láncolt resource: a kérés a gameResource értékéből készül (GET /api/games?category=Stratégiai).
  // Amíg az töltődik vagy hibás, a chain() ezt az állapotot adja tovább, és kérés sem megy.
  // Ha a függvény undefined-ot ad, a resource 'idle' marad.
  protected sameCategory = httpResource(
    ({ chain }) => {
      const game = chain(this.gameResource);
      return game ? { url: `${API_URL}/games`, params: { category: game.category } } : undefined;
    },
    { parse: unwrap<BoardGame[]>, defaultValue: [] },
  );

  protected similar = computed(() =>
    this.sameCategory.hasValue() ? this.sameCategory.value().filter((g) => g.id !== this.id()) : [],
  );

  protected errorMessage = computed(() => {
    const err = this.gameResource.error();
    return err ? this.gameService.errorMessage(err as HttpErrorResponse) : null;
  });

  protected onDelete(game: BoardGame): void {
    if (!confirm(`Biztosan törlöd: ${game.name}?`)) {
      return;
    }
    // Csak a sikeres törlés UTÁN navigálunk el
    this.gameService.remove(game).subscribe({
      next: () => this.router.navigate(['/games']),
      error: (err: HttpErrorResponse) => alert(this.gameService.errorMessage(err)),
    });
  }
}
