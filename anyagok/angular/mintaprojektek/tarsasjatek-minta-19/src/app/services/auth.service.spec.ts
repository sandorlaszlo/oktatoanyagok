import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router, provideRouter } from '@angular/router';
import { AuthService } from './auth.service';
import { authInterceptor } from '../interceptors/auth.interceptor';
import { API_URL } from '../api.config';

describe('AuthService és authInterceptor', () => {
  let auth: AuthService;
  let http: HttpTestingController;
  let client: HttpClient;

  const user = { id: 2, name: 'Teszt Elek', email: 'test@example.com', isAdmin: false };

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
    client = TestBed.inject(HttpClient);
  });

  afterEach(() => http.verify());

  function login(): void {
    auth.login('test@example.com', 'password').subscribe();
    http.expectOne(`${API_URL}/login`).flush({ user, token: '1|abc' });
  }

  it('bejelentkezés után eltárolja a tokent és a felhasználót', () => {
    expect(auth.isLoggedIn()).toBe(false);
    login();
    expect(auth.isLoggedIn()).toBe(true);
    expect(auth.user()?.name).toBe('Teszt Elek');
    expect(localStorage.getItem('tarsasjatek-auth')).toContain('1|abc');
  });

  it('bejelentkezés előtt nem tesz Authorization fejlécet a kérésbe', () => {
    client.get(`${API_URL}/games`).subscribe();
    const req = http.expectOne(`${API_URL}/games`);
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({ data: [] });
  });

  it('bejelentkezés után a saját API kéréseibe beteszi a tokent', () => {
    login();
    client.get(`${API_URL}/games`).subscribe();
    const req = http.expectOne(`${API_URL}/games`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer 1|abc');
    req.flush({ data: [] });
  });

  it('más címre nem küldi a tokent', () => {
    login();
    client.get('https://api.example.com/weather').subscribe();
    const req = http.expectOne('https://api.example.com/weather');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('401-es válaszra kijelentkeztet, és a belépésre navigál', () => {
    const router = TestBed.inject(Router);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    login();

    client.patch(`${API_URL}/games/5`, { lent: true }).subscribe({ error: () => {} });
    http.expectOne(`${API_URL}/games/5`).flush({ message: 'Authentication required.' }, { status: 401, statusText: 'Unauthorized' });

    expect(auth.isLoggedIn()).toBe(false);
    expect(localStorage.getItem('tarsasjatek-auth')).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { returnUrl: '/' } });
  });
});
