import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { BoardGame, NewBoardGame } from '../models/board-game.model';
import { ApiResponse } from '../models/api-response.model';
import { API_URL } from '../api.config';

// A HTTP kérések a Laravel API felé. A válasz a data kulcs alatt van,
// ezt a map() csomagolja ki, így a service-ek továbbra is BoardGame-et kapnak.
@Injectable({
  providedIn: 'root',
})
export class GameApiService {
  private http = inject(HttpClient);
  private url = `${API_URL}/games`;

  // GET /api/games
  getAll(): Observable<BoardGame[]> {
    return this.http.get<ApiResponse<BoardGame[]>>(this.url).pipe(map((res) => res.data));
  }

  // GET /api/games?name=cat – név szerinti keresés (részletre is)
  findByName(name: string): Observable<BoardGame[]> {
    const params = new HttpParams().set('name', name);
    return this.http.get<ApiResponse<BoardGame[]>>(this.url, { params }).pipe(map((res) => res.data));
  }

  // GET /api/games/3
  getById(id: number): Observable<BoardGame> {
    return this.http.get<ApiResponse<BoardGame>>(`${this.url}/${id}`).pipe(map((res) => res.data));
  }

  // POST /api/games – a válasz (201) a mentett játék, már id-vel
  create(game: NewBoardGame): Observable<BoardGame> {
    return this.http.post<ApiResponse<BoardGame>>(this.url, game).pipe(map((res) => res.data));
  }

  // PUT /api/games/3 – a teljes játékot cseréli
  update(id: number, game: NewBoardGame): Observable<BoardGame> {
    return this.http.put<ApiResponse<BoardGame>>(`${this.url}/${id}`, game).pipe(map((res) => res.data));
  }

  // PATCH /api/games/3 – csak a megadott mezőket módosítja
  patch(id: number, changes: Partial<BoardGame>): Observable<BoardGame> {
    return this.http
      .patch<ApiResponse<BoardGame>>(`${this.url}/${id}`, changes)
      .pipe(map((res) => res.data));
  }

  // DELETE /api/games/3 – 204, nincs törzs
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
