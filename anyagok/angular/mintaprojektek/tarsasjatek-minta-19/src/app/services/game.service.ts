import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { BoardGame, NewBoardGame } from '../models/board-game.model';
import { GameFilterModel, emptyFilter } from '../models/game-filter.model';
import { GameApiService } from './game-api.service';
import { API_URL } from '../api.config';
import { unwrap } from '../models/api-response.model';

// A játékok állapota az alkalmazásban. A lista egy httpResource: a kérést az Angular
// indítja el, az eredmény és az állapot (töltődik, hiba) signalokban érhető el.
@Injectable({
  providedIn: 'root',
})
export class GameService {
  private api = inject(GameApiService);

  // GET /api/games: a kérés a service létrejöttekor magától elmegy.
  // A parse a Laravel válaszából ({ data: [...] }) kicsomagolja a tömböt.
  private gamesResource = httpResource(() => `${API_URL}/games`, {
    parse: unwrap<BoardGame[]>,
    defaultValue: [],
  });

  // Hibás állapotban a value() kivételt dob, ezért előbb a hasValue()-t kérdezzük
  readonly games = computed(() => (this.gamesResource.hasValue() ? this.gamesResource.value() : []));
  readonly loading = this.gamesResource.isLoading;
  readonly error = computed(() => {
    const err = this.gamesResource.error();
    return err ? this.errorMessage(err as HttpErrorResponse) : null;
  });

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

  // Újratöltés (pl. az „Újra” gombra): ugyanaz a kérés még egyszer
  load(): void {
    this.gamesResource.reload();
  }

  // A módosító műveletek maradnak Observable-ök, a hívó iratkozik fel.
  // Siker után a resource értékét helyben frissítjük (update): nem kell újra lekérni
  // a teljes listát. Ettől a resource állapota 'local' lesz.

  // CREATE
  add(game: NewBoardGame): Observable<BoardGame> {
    return this.api.create(game).pipe(
      tap((created) => this.gamesResource.update((games) => [...games, created])),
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
      tap(() => this.gamesResource.update((games) => games.filter((g) => g.id !== game.id))),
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
      return 'A szerver nem érhető el. Fut a Laravel (php artisan serve)?';
    }
    if (err.status === 401) {
      return 'Ehhez be kell jelentkezni.';
    }
    if (err.status === 403) {
      return 'Ehhez nincs jogod.';
    }
    if (err.status === 404) {
      return 'Nincs ilyen játék.';
    }
    if (err.status === 422) {
      return 'Az adatok hibásak, nézd meg a jelölt mezőket.';
    }
    return `Hiba történt (${err.status} ${err.statusText}).`;
  }

  private replace(saved: BoardGame): void {
    this.gamesResource.update((games) => games.map((g) => (g.id === saved.id ? saved : g)));
  }
}
