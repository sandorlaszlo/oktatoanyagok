import { Component, inject } from '@angular/core';
import { GameService } from './services/game.service';
import { GameFilterModel } from './models/game-filter.model';
import { EveningPanel } from './components/evening-panel/evening-panel';
import { GameForm } from './components/game-form/game-form';
import { GameFilter } from './components/game-filter/game-filter';
import { GameList } from './components/game-list/game-list';

@Component({
  imports: [EveningPanel, GameForm, GameFilter, GameList],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = 'Társasjáték-gyűjtemény';

  // A service-t az inject() függvénnyel kérjük el az Angulartól
  private gameService = inject(GameService);

  protected categories: string[] = this.gameService.getCategories();

  protected onFilterChanged(filter: GameFilterModel): void {
    this.gameService.setFilter(filter);
  }
}
