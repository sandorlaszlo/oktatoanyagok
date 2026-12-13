import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BoardGame, NewBoardGame } from '../models/board-game.model';
import { API_URL } from '../api.config';

// Csak a HTTP kérések: minden metódus egy Observable-t ad vissza.
// A kérés csak akkor megy el, amikor valaki feliratkozik rá (subscribe).
@Injectable({
  providedIn: 'root',
})
export class GameApiService {
  private http = inject(HttpClient);
  private url = `${API_URL}/games`;

  // GET /games
  getAll(): Observable<BoardGame[]> {
    return this.http.get<BoardGame[]>(this.url);
  }

  // GET /games?name_like=catan – név szerinti keresés (kis- és nagybetűtől függetlenül, részletre is)
  findByName(name: string): Observable<BoardGame[]> {
    const params = new HttpParams().set('name_like', name);
    return this.http.get<BoardGame[]>(this.url, { params });
  }

  // GET /games/3
  getById(id: number): Observable<BoardGame> {
    return this.http.get<BoardGame>(`${this.url}/${id}`);
  }

  // POST /games – a válasz a mentett játék, már id-vel
  create(game: NewBoardGame): Observable<BoardGame> {
    return this.http.post<BoardGame>(this.url, game);
  }

  // PUT /games/3 – a teljes játékot cseréli
  update(id: number, game: NewBoardGame): Observable<BoardGame> {
    return this.http.put<BoardGame>(`${this.url}/${id}`, game);
  }

  // PATCH /games/3 – csak a megadott mezőket módosítja
  patch(id: number, changes: Partial<BoardGame>): Observable<BoardGame> {
    return this.http.patch<BoardGame>(`${this.url}/${id}`, changes);
  }

  // DELETE /games/3
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
