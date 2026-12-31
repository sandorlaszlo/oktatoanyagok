import {
  debounce,
  max,
  maxLength,
  min,
  minLength,
  required,
  schema,
  validate,
  validateHttp,
} from '@angular/forms/signals';
import { BoardGame } from '../models/board-game.model';
import { API_URL } from '../api.config';
import { GameFormModel } from './game-form.model';
import { ApiResponse } from '../models/api-response.model';

export const MAX_TAGS = 3;

// Az űrlap szabályai egy sémában. A séma függvénye egyszer fut le: a g a modell
// „útvonalait” adja (g.name, g.players.min …), a szabályok ezekre kerülnek.
// exceptId: szerkesztéskor a saját id, mert a saját neve nem számít foglaltnak.
export function gameFormSchema(exceptId: () => number | null) {
  return schema<GameFormModel>((g) => {
    // Név: kötelező, 2–40 karakter
    required(g.name, { message: 'A név megadása kötelező.' });
    minLength(g.name, 2, { message: 'A név legalább 2 karakter legyen.' });
    maxLength(g.name, 40, { message: 'A név legfeljebb 40 karakter lehet.' });
    // A név csak a mező elhagyásakor kerül a modellbe (mint az updateOn: 'blur')
    debounce(g.name, 'blur');
    // Aszinkron ellenőrzés a szerveren. Csak akkor fut, ha a szinkron szabályok már teljesülnek.
    validateHttp(g.name, {
      request: ({ value }) => ({ url: `${API_URL}/games`, params: { name: value().trim() } }),
      onSuccess: (res: ApiResponse<BoardGame[]>, { value }) => {
        const name = value().trim().toLowerCase();
        const taken = res.data.some((game) => game.name.toLowerCase() === name && game.id !== exceptId());
        return taken ? { kind: 'nameTaken', message: 'Ilyen nevű játék már van a gyűjteményben.' } : null;
      },
      // Ha a szerver nem érhető el, ne akadályozza az űrlapot (a mentésnél úgyis kiderül)
      onError: () => null,
    });

    required(g.category, { message: 'Válassz kategóriát.' });

    // Játékosszám: mindkettő 1 és 20 között
    for (const p of [g.players.min, g.players.max]) {
      required(p, { message: 'Add meg a játékosszámot.' });
      min(p, 1, { message: '1 és 20 közötti számot adj meg.' });
      max(p, 20, { message: '1 és 20 közötti számot adj meg.' });
    }
    // Két mező összefüggése: a valueOf() egy másik mező értékét adja
    validate(g.players.max, ({ value, valueOf }) => {
      const minPlayers = valueOf(g.players.min);
      const maxPlayers = value();
      if (minPlayers !== null && maxPlayers !== null && maxPlayers < minPlayers) {
        return { kind: 'playersRange', message: 'A maximum nem lehet kisebb a minimumnál.' };
      }
      return null;
    });

    required(g.playTime, { message: 'Add meg a játékidőt.' });
    min(g.playTime, 5, { message: '5 és 600 közötti számot adj meg.' });
    max(g.playTime, 600, { message: '5 és 600 közötti számot adj meg.' });

    // Csúszka: a min/max szabály a mező min és max attribútumát is beállítja
    min(g.rating, 1);
    max(g.rating, 5);

    required(g.price, { message: 'Add meg a vételárat.' });
    min(g.price, 0, { message: 'Adj meg egy 0 vagy nagyobb összeget.' });

    required(g.purchasedAt, { message: 'Add meg a vásárlás napját.' });

    // Saját szabály egy tömbre
    validate(g.tags, ({ value }) =>
      value().length > MAX_TAGS
        ? { kind: 'maxItems', message: `Legfeljebb ${MAX_TAGS} címke választható (most ${value().length}).` }
        : null,
    );
  });
}
