import { emptyGameForm, toGameForm, toNewGame } from './game-form.model';
import { makeGame } from '../testing/test-data';

describe('game-form.model', () => {
  it('az üres űrlapon a számmezők null értékűek', () => {
    const model = emptyGameForm();
    expect(model.players).toEqual({ min: null, max: null });
    expect(model.price).toBeNull();
    expect(model.rating).toBe(3);
  });

  it('a játékból űrlapmodell, és vissza ugyanaz lesz', () => {
    const game = makeGame();
    const { id, ...rest } = game;
    expect(toNewGame(toGameForm(game), game.lent)).toEqual(rest);
  });

  it('mentéskor levágja a név körüli szóközöket', () => {
    const model = { ...toGameForm(makeGame()), name: '  Azul ' };
    expect(toNewGame(model, false).name).toBe('Azul');
  });

  it('a címkék tömbjéről másolatot készít', () => {
    const game = makeGame();
    const model = toGameForm(game);
    model.tags.push('új');
    expect(game.tags).toEqual(['kocka', 'kereskedés']);
  });
});
