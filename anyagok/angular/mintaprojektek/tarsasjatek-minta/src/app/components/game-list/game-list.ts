import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { GameService } from '../../services/game.service';
import { GameCard } from '../game-card/game-card';

@Component({
  imports: [GameCard],
  selector: 'app-game-list',
  styleUrl: './game-list.css',
  // A lista a service-ből olvas, és nincs @Input-ja: ha máshol (űrlap, kártya, szűrő)
  // változik az adat, OnPush mellett nem frissülne. Ezért Eager.
  changeDetection: ChangeDetectionStrategy.Eager,
  templateUrl: './game-list.html',
})
export class GameList {
  // Nem private, mert a sablon közvetlenül a service-től kéri a listát
  protected gameService = inject(GameService);
}
