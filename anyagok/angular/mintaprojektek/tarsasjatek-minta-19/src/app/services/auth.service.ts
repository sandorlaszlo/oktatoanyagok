import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, finalize, map, tap } from 'rxjs';
import { LoginResponse, User } from '../models/user.model';
import { API_URL } from '../api.config';

const STORAGE_KEY = 'tarsasjatek-auth';

interface StoredAuth {
  token: string;
  user: User;
}

// A bejelentkezés állapota. A token és a felhasználó a localStorage-ba is kerül,
// így az oldal újratöltése után is bejelentkezve marad.
@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);

  private state = signal<StoredAuth | null>(readStorage());

  readonly user = computed(() => this.state()?.user ?? null);
  readonly token = computed(() => this.state()?.token ?? null);
  readonly isLoggedIn = computed(() => this.state() !== null);
  readonly isAdmin = computed(() => this.state()?.user.isAdmin ?? false);

  // POST /api/login – siker esetén elmenti a tokent
  login(email: string, password: string): Observable<User> {
    return this.http.post<LoginResponse>(`${API_URL}/login`, { email, password }).pipe(
      tap((res) => this.save({ token: res.token, user: res.user })),
      map((res) => res.user),
    );
  }

  // POST /api/logout – a szerveren törli a tokent; helyben akkor is kijelentkeztet,
  // ha a kérés hibára fut (finalize: sikernél és hibánál is lefut)
  logout(): Observable<void> {
    return this.http.post<void>(`${API_URL}/logout`, {}).pipe(finalize(() => this.clear()));
  }

  clear(): void {
    this.state.set(null);
    localStorage.removeItem(STORAGE_KEY);
  }

  private save(auth: StoredAuth): void {
    this.state.set(auth);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(auth));
  }
}

function readStorage(): StoredAuth | null {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? (JSON.parse(raw) as StoredAuth) : null;
  } catch {
    return null;
  }
}
