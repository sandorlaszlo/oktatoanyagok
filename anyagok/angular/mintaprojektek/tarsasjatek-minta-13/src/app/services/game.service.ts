import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { BoardGame, NewBoardGame } from '../models/board-game.model';
import { GameFilterModel, emptyFilter } from '../models/game-filter.model';
import { GameApiService } from './game-api.service';

// A játékok állapota az alkalmazásban. Az adat a szerverről jön (GameApiService),
// és signalokban tárolódik, így minden sablon magától frissül, amikor megérkezik.
@Injectable({
  providedIn: 'root',
})
export class GameService {
  private api = inject(GameApiService);

  // Írni csak a service tudja, kívülről a csak olvasható változat látszik
  private gamesState = signal<BoardGame[]>([]);
  private loadingState = signal(false);
  private errorState = signal<string | null>(null);

  readonly games = this.gamesState.asReadonly();
  readonly loading = this.loadingState.asReadonly();
  readonly error = this.errorState.asReadonly();

  private filter = signal<GameFilterModel>(emptyFilter());

  // A szűrés a böngészőben marad, mint eddig
  readonly filtered = computed(() => {
    const f = this.filter();
    const name = f.name.trim().toLowerCase();
    return this.games().filter(
      (game) =>
        game.name.toLowerCase().includes(name) &&
        (f.category === '' || game.category === f.category) &&
        (f.players === null || (game.minPlayers <= f.players && f.players <= game.maxPlayers)) &&
        (f.maxTime === null || game.playTime <= f.maxTime) &&
        (!f.onlyAvailable || !game.lent),
    );
  });

  readonly categories = computed(() =>
    this.games()
      .map((game) => game.category)
      .filter((category, index, all) => all.indexOf(category) === index)
      .sort(),
  );

  readonly totalValue = computed(() => this.filtered().reduce((sum, game) => sum + game.price, 0));

  readonly averageRating = computed(() => {
    const games = this.filtered();
    return games.length === 0 ? 0 : games.reduce((sum, game) => sum + game.rating, 0) / games.length;
  });

  // READ: a lista betöltése. Itt a service iratkozik fel, és az eredményt a signalokba írja.
  load(): void {
    this.loadingState.set(true);
    this.errorState.set(null);
    this.api.getAll().subscribe({
      next: (games) => {
        this.gamesState.set(games);
        this.loadingState.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.errorState.set(this.errorMessage(err));
        this.loadingState.set(false);
      },
    });
  }

  // A módosító műveletek Observable-t adnak vissza: a hívó iratkozik fel,
  // így ő dönti el, mi történjen siker (pl. navigálás) vagy hiba esetén.
  // A tap() a sikeres válasz után frissíti a listát, a választ nem változtatja.

  // CREATE
  add(game: NewBoardGame): Observable<BoardGame> {
    return this.api.create(game).pipe(
      tap((created) => this.gamesState.update((games) => [...games, created])),
    );
  }

  // UPDATE: a szerver válasza (a mentett játék) kerül a régi helyére
  update(id: number, game: NewBoardGame): Observable<BoardGame> {
    return this.api.update(id, game).pipe(tap((saved) => this.replace(saved)));
  }

  toggleLent(game: BoardGame): Observable<BoardGame> {
    return this.api.patch(game.id, { lent: !game.lent }).pipe(tap((saved) => this.replace(saved)));
  }

  // DELETE
  remove(game: BoardGame): Observable<void> {
    return this.api.delete(game.id).pipe(
      tap(() => this.gamesState.update((games) => games.filter((g) => g.id !== game.id))),
    );
  }

  setFilter(filter: GameFilterModel): void {
    this.filter.set({ ...filter });
  }

  isNameTaken(name: string, exceptId: number | null = null): boolean {
    const lower = name.trim().toLowerCase();
    return this.games().some((g) => g.name.toLowerCase() === lower && g.id !== exceptId);
  }

  // Érthető hibaüzenet a HTTP hibából
  errorMessage(err: HttpErrorResponse): string {
    if (err.status === 0) {
      return 'A szerver nem érhető el. Fut a json-server?';
    }
    if (err.status === 404) {
      return 'Nincs ilyen játék.';
    }
    return `Hiba történt (${err.status} ${err.statusText}).`;
  }

  private replace(saved: BoardGame): void {
    this.gamesState.update((games) => games.map((g) => (g.id === saved.id ? saved : g)));
  }
}
