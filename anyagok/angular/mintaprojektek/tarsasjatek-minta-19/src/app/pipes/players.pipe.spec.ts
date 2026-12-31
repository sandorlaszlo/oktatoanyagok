import { PlayersPipe } from './players.pipe';

describe('PlayersPipe', () => {
  const pipe = new PlayersPipe();

  it('tartományt ír ki, ha a két szám különbözik', () => {
    expect(pipe.transform(3, 4)).toBe('3–4 fő');
  });

  it('egy számot ír ki, ha a kettő egyenlő', () => {
    expect(pipe.transform(2, 2)).toBe('2 fő');
  });
});
