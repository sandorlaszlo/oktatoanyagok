import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { GameApiService } from './game-api.service';
import { API_URL } from '../api.config';
import { makeGame } from '../testing/test-data';

// HTTP teszt valódi szerver nélkül: a HttpTestingController elkapja a kéréseket,
// és a teszt adja meg a választ (flush).
describe('GameApiService', () => {
  let api: GameApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    api = TestBed.inject(GameApiService);
    http = TestBed.inject(HttpTestingController);
  });

  // Minden teszt után: nem maradt megválaszolatlan vagy váratlan kérés
  afterEach(() => http.verify());

  it('a getAll() kicsomagolja a data tömböt', () => {
    let result: unknown;
    api.getAll().subscribe((games) => (result = games));

    const req = http.expectOne(`${API_URL}/games`);
    expect(req.request.method).toBe('GET');
    req.flush({ data: [makeGame(), makeGame({ id: 2, name: 'Azul' })] });

    expect(result).toEqual([makeGame(), makeGame({ id: 2, name: 'Azul' })]);
  });

  it('a findByName() name paraméterrel keres', () => {
    api.findByName('cat').subscribe();
    const req = http.expectOne((r) => r.url === `${API_URL}/games`);
    expect(req.request.params.get('name')).toBe('cat');
    req.flush({ data: [] });
  });

  it('a create() POST-ot küld a játékkal, és a mentett játékot adja', () => {
    const { id, ...newGame } = makeGame();
    let saved: unknown;
    api.create(newGame).subscribe((game) => (saved = game));

    const req = http.expectOne(`${API_URL}/games`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(newGame);
    req.flush({ data: makeGame({ id: 13 }) }, { status: 201, statusText: 'Created' });

    expect(saved).toEqual(makeGame({ id: 13 }));
  });

  it('a 422-es hibát a hívó kapja meg', () => {
    let status = 0;
    api.create(makeGame()).subscribe({ error: (err) => (status = err.status) });

    http
      .expectOne(`${API_URL}/games`)
      .flush({ message: 'Hibás adatok', errors: { name: ['Foglalt név.'] } }, { status: 422, statusText: 'Unprocessable Content' });

    expect(status).toBe(422);
  });
});
