import { BoardGame } from '../models/board-game.model';

// Tesztadat: egy játék, amelynek bármelyik mezője felülírható
export function makeGame(changes: Partial<BoardGame> = {}): BoardGame {
  return {
    id: 1,
    name: 'Catan',
    category: 'Stratégiai',
    minPlayers: 3,
    maxPlayers: 4,
    playTime: 75,
    rating: 4,
    tags: ['kocka', 'kereskedés'],
    lent: false,
    price: 14990,
    purchasedAt: '2021-12-24',
    ...changes,
  };
}
