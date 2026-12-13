import { Component, OnInit, inject } from '@angular/core';
import { GameService } from '../../services/game.service';
import { GameFilterModel } from '../../models/game-filter.model';
import { GameFilter } from '../../components/game-filter/game-filter';
import { GameList } from '../../components/game-list/game-list';

@Component({
  imports: [GameFilter, GameList],
  selector: 'app-game-list-page',
  styleUrl: './game-list-page.css',
  templateUrl: './game-list-page.html',
})
export class GameListPage implements OnInit {
  protected gameService = inject(GameService);

  // Az oldal megnyitásakor mindig friss adat a szerverről
  ngOnInit(): void {
    this.gameService.load();
  }

  protected onFilterChanged(filter: GameFilterModel): void {
    this.gameService.setFilter(filter);
  }
}
