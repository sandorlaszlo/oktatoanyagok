import { Component, inject } from '@angular/core';
import { DecimalPipe, CurrencyPipe, PercentPipe } from '@angular/common';
import { GameService } from '../../services/game.service';
import { GameCard } from '../game-card/game-card';

@Component({
  imports: [GameCard, DecimalPipe, CurrencyPipe, PercentPipe],
  selector: 'app-game-list',
  styleUrl: './game-list.css',
  // Nincs már Eager: a sablon signalokat olvas, ezek változása magától frissít
  templateUrl: './game-list.html',
})
export class GameList {
  protected gameService = inject(GameService);
}
