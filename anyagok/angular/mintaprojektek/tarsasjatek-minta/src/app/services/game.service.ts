import { Injectable, inject } from '@angular/core';
import { BoardGame } from '../models/board-game.model';
import { GameFilterModel, emptyFilter } from '../models/game-filter.model';
import { GAMES } from '../data/games.data';
import { EveningService } from './evening.service';

// A játékok adatai és a rajtuk végzett műveletek (CRUD) egy helyen.
// A komponensek nem tudják, honnan jön az adat: ezt a service-től kérik.
// Létrehozás: ng g s services/game --type=service
@Injectable({
  providedIn: 'root',
})
export class GameService {
  // Kívülről nem írható: csak a metódusokon keresztül változhat
  private games: BoardGame[] = [...GAMES];

  // Egy service is kérhet másik service-t: törléskor a játékestből is ki kell venni
  private eveningService = inject(EveningService);

  // Az aktuális szűrő és az eredménye. Felvétel, módosítás és törlés után újra kell
  // szűrni, különben a lista a régi állapotot mutatná.
  private currentFilter: GameFilterModel = emptyFilter();
  private filteredGames: BoardGame[] = [];

  // A kategóriák egyszer, induláskor gyűlnek ki (az űrlapon csak ezekből lehet választani)
  private categories: string[] = [];

  constructor() {
    this.categories = this.games
      .map((game) => game.category)
      .filter((category, index, all) => all.indexOf(category) === index)
      .sort();
    this.applyFilter();
  }

  getAll(): BoardGame[] {
    return this.games;
  }

  // A sablonok mindig ezt kérik le, ezért változás után is a friss lista látszik
  getFiltered(): BoardGame[] {
    return this.filteredGames;
  }

  getCategories(): string[] {
    return this.categories;
  }

  // Szerkesztésnél a saját neve nem számít foglaltnak, ezért megadható, kit hagyjon ki
  isNameTaken(name: string, except: BoardGame | null = null): boolean {
    const lower = name.trim().toLowerCase();
    return this.games.some((g) => g.name.toLowerCase() === lower && g !== except);
  }

  // CREATE: az id-t a service adja (a legnagyobb meglévő + 1)
  add(game: BoardGame): void {
    game.id = Math.max(0, ...this.games.map((g) => g.id)) + 1;
    this.games.push(game);
    this.applyFilter();
  }

  // UPDATE: a meglévő objektum mezőit írja felül. Nem cseréli le az objektumot,
  // így a játékestben lévő ugyanaz a példány is frissül.
  // Partial<BoardGame>: a BoardGame mezői közül bármennyi megadható.
  update(game: BoardGame, changes: Partial<BoardGame>): void {
    Object.assign(game, changes);
    this.applyFilter();
  }

  // DELETE: a listából és a játékestből is
  remove(game: BoardGame): void {
    this.games = this.games.filter((g) => g !== game);
    this.eveningService.remove(game);
    this.applyFilter();
  }

  toggleLent(game: BoardGame): void {
    this.update(game, { lent: !game.lent });
  }

  setFilter(filter: GameFilterModel): void {
    this.currentFilter = { ...filter };
    this.applyFilter();
  }

  private applyFilter(): void {
    const f = this.currentFilter;
    const name = f.name.trim().toLowerCase();
    this.filteredGames = this.games.filter(
      (game) =>
        game.name.toLowerCase().includes(name) &&
        (f.category === '' || game.category === f.category) &&
        (f.players === null || (game.minPlayers <= f.players && f.players <= game.maxPlayers)) &&
        (f.maxTime === null || game.playTime <= f.maxTime) &&
        (!f.onlyAvailable || !game.lent),
    );
  }
}
