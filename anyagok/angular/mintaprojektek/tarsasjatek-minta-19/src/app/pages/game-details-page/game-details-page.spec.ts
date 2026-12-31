import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { LOCALE_ID } from '@angular/core';
import { registerLocaleData } from '@angular/common';
import localeHu from '@angular/common/locales/hu';
import { provideRouter } from '@angular/router';
import { GameDetailsPage } from './game-details-page';
import { API_URL } from '../../api.config';
import { makeGame } from '../../testing/test-data';

registerLocaleData(localeHu);

// A httpResource-ot is a HttpTestingController szolgálja ki
describe('GameDetailsPage', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [GameDetailsPage],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LOCALE_ID, useValue: 'hu' },
      ],
    });
    http = TestBed.inject(HttpTestingController);
  });

  async function open(id: string) {
    const fixture = TestBed.createComponent(GameDetailsPage);
    // Az útvonal paramétere szövegként érkezne: /games/1
    fixture.componentRef.setInput('id', id);
    // A resource a változásészleléskor küldi a kérést
    fixture.detectChanges();
    // Az oldal a GameService-t is használja (hibaüzenet, törlés), annak a listája
    // is egy httpResource: erre a kérésre is válaszolni kell
    http.expectOne(`${API_URL}/games`).flush({ data: [] });
    return fixture;
  }

  it('betöltés közben a Betöltés… szöveget mutatja, utána a játékot', async () => {
    const fixture = await open('1');
    expect(fixture.nativeElement.textContent).toContain('Betöltés…');

    http.expectOne(`${API_URL}/games/1`).flush({ data: makeGame() });
    // A httpResource a választ egy mikrotaszkkal később adja át (await Promise.resolve()),
    // a tick() pedig lefuttatja a változásészlelést. A whenStable() itt még nem térne
    // vissza, mert a láncolt resource kérése válaszra vár.
    await Promise.resolve();
    TestBed.tick();

    expect(fixture.nativeElement.querySelector('h1').textContent).toContain('Catan');
    // A láncolt resource csak most, a játék után kérdez a kategóriára
    const similar = http.expectOne((r) => r.url === `${API_URL}/games` && r.params.get('category') === 'Stratégiai');
    similar.flush({ data: [makeGame(), makeGame({ id: 7, name: 'Splendor' })] });
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain('Splendor');
  });

  it('404-nél a hibaüzenetet mutatja', async () => {
    const fixture = await open('99');
    http
      .expectOne(`${API_URL}/games/99`)
      .flush({ message: 'Not found' }, { status: 404, statusText: 'Not Found' });
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain('Nincs ilyen játék.');
  });
});
