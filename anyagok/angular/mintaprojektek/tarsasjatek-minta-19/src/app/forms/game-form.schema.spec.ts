import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { form } from '@angular/forms/signals';
import { gameFormSchema } from './game-form.schema';
import { emptyGameForm, toGameForm } from './game-form.model';
import { API_URL } from '../api.config';
import { makeGame } from '../testing/test-data';

// A Signal Forms szabályai sablon nélkül is tesztelhetők: a form() egy signalból készül
describe('gameFormSchema', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });

  // A form() injektálási környezetet kér (a validateHttp miatt is)
  function createForm(model = emptyGameForm(), exceptId: number | null = null) {
    return TestBed.runInInjectionContext(() => form(signal(model), gameFormSchema(() => exceptId)));
  }

  const kinds = (errors: { kind: string }[]) => errors.map((e) => e.kind);

  it('az üres űrlap érvénytelen, a név kötelező', () => {
    const f = createForm();
    expect(f().valid()).toBe(false);
    expect(kinds(f.name().errors())).toEqual(['required']);
  });

  it('a maximum nem lehet kisebb a minimumnál', () => {
    const f = createForm();
    f.players.min().value.set(4);
    f.players.max().value.set(2);
    expect(kinds(f.players.max().errors())).toEqual(['playersRange']);
  });

  it('legfeljebb 3 címke választható', () => {
    const f = createForm();
    f.tags().value.set(['kártya', 'kocka', 'lapka', 'szavak']);
    expect(f.tags().getError('maxItems')?.message).toContain('most 4');
  });

  it('a foglalt nevet a szerver válasza alapján jelzi', async () => {
    const f = createForm({ ...toGameForm(makeGame()), name: 'catan' });
    TestBed.tick();

    const req = TestBed.inject(HttpTestingController).expectOne((r) => r.url === `${API_URL}/games`);
    expect(req.request.params.get('name')).toBe('catan');
    expect(f.name().pending()).toBe(true);

    req.flush({ data: [makeGame({ id: 1, name: 'Catan' })] });
    await Promise.resolve();

    expect(kinds(f.name().errors())).toEqual(['nameTaken']);
    expect(f().valid()).toBe(false);
  });

  it('szerkesztéskor a saját neve nem foglalt', async () => {
    const f = createForm(toGameForm(makeGame()), 1);
    TestBed.tick();
    TestBed.inject(HttpTestingController)
      .expectOne((r) => r.url === `${API_URL}/games`)
      .flush({ data: [makeGame({ id: 1 })] });
    await Promise.resolve();

    expect(f.name().errors()).toEqual([]);
    expect(f().valid()).toBe(true);
  });
});
