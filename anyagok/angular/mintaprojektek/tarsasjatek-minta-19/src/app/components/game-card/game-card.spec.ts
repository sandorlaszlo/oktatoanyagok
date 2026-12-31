import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { LOCALE_ID, signal } from '@angular/core';
import { registerLocaleData } from '@angular/common';
import localeHu from '@angular/common/locales/hu';
import { provideRouter } from '@angular/router';
import { GameCard } from './game-card';
import { AuthService } from '../../services/auth.service';
import { EveningService } from '../../services/evening.service';
import { API_URL } from '../../api.config';
import { makeGame } from '../../testing/test-data';

registerLocaleData(localeHu);

describe('GameCard', () => {
  // Egy kitalált AuthService: a teszt állítja, ki van bejelentkezve
  const loggedIn = signal(false);
  const admin = signal(false);

  beforeEach(() => {
    loggedIn.set(false);
    admin.set(false);
    TestBed.configureTestingModule({
      imports: [GameCard],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LOCALE_ID, useValue: 'hu' },
        { provide: AuthService, useValue: { isLoggedIn: loggedIn, isAdmin: admin } },
      ],
    });
  });

  async function render(game = makeGame()) {
    const fixture = TestBed.createComponent(GameCard);
    // A bemenet beállítása kívülről, ahogy a szülő sablonja tenné
    fixture.componentRef.setInput('game', game);
    fixture.detectChanges();
    // A kártya az EveningService-en át a GameService listáját is használja: az a
    // httpResource elküldi a GET /api/games kérést. Amíg nincs rá válasz, az alkalmazás
    // „dolgozik”, és a whenStable() nem térne vissza. Ezért válaszolunk rá.
    TestBed.inject(HttpTestingController).expectOne(`${API_URL}/games`).flush({ data: [] });
    await fixture.whenStable();
    return fixture;
  }

  function buttons(el: HTMLElement): string[] {
    return [...el.querySelectorAll('button, a')].map((b) => b.textContent!.trim());
  }

  it('kiírja a játék adatait magyar formátumban', async () => {
    const el: HTMLElement = (await render()).nativeElement;
    expect(el.querySelector('h2')?.textContent).toContain('Catan');
    expect(el.textContent).toContain('3–4 fő');
    expect(el.textContent).toContain('1 óra 15 perc');
    // A magyar pénznemformátum nem sima szóközt használ, ezért reguláris kifejezés: \s
    expect(el.textContent).toMatch(/14\s990\sFt/);
  });

  it('vendégnek nem mutat módosító gombot', async () => {
    const el: HTMLElement = (await render()).nativeElement;
    expect(buttons(el)).toEqual(['Catan', 'Játékestre']);
  });

  it('bejelentkezve szerkeszthet, de törölni csak az admin tud', async () => {
    loggedIn.set(true);
    const fixture = await render();
    expect(buttons(fixture.nativeElement)).toEqual(['Catan', 'Csere', 'Játékestre', 'Szerkesztés']);

    admin.set(true);
    await fixture.whenStable();
    expect(buttons(fixture.nativeElement)).toContain('Törlés');
  });

  it('a Játékestre gomb a játékestbe teszi a játékot', async () => {
    const fixture = await render();
    const evening = TestBed.inject(EveningService);
    const spy = vi.spyOn(evening, 'add');

    const button = [...fixture.nativeElement.querySelectorAll('button')].find(
      (b: HTMLButtonElement) => b.textContent!.trim() === 'Játékestre',
    ) as HTMLButtonElement;
    button.click();

    expect(spy).toHaveBeenCalledWith(makeGame());
  });
});
