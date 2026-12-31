import { PlayTimePipe } from './play-time.pipe';

// A pipe egy sima osztály: Angular nélkül, közvetlenül tesztelhető
describe('PlayTimePipe', () => {
  const pipe = new PlayTimePipe();

  it('egy óránál rövidebb időt percben ír ki', () => {
    expect(pipe.transform(45)).toBe('45 perc');
  });

  // Ugyanaz a teszt több bemenettel: táblázatos teszt
  it.each([
    [60, '1 óra'],
    [75, '1 óra 15 perc'],
    [120, '2 óra'],
    [0, '0 perc'],
  ])('%i perc → %s', (minutes, expected) => {
    expect(pipe.transform(minutes)).toBe(expected);
  });
});
