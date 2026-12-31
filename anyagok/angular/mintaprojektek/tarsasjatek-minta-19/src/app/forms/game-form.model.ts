import { BoardGame, NewBoardGame } from '../models/board-game.model';

// Az űrlap modellje: egy sima objektum, olyan alakú, amilyen az űrlap.
// A számmezők üresen null értékűek, ezért a típusuk number | null.
export interface GameFormModel {
  name: string;
  category: string;
  players: { min: number | null; max: number | null };
  playTime: number | null;
  rating: number;
  price: number | null;
  purchasedAt: string;
  tags: string[];
}

// Új játék: üres űrlap
export function emptyGameForm(): GameFormModel {
  return {
    name: '',
    category: '',
    players: { min: null, max: null },
    playTime: null,
    rating: 3,
    price: null,
    purchasedAt: '',
    tags: [],
  };
}

// Szerkesztés: a betöltött játékból űrlapmodell
export function toGameForm(game: BoardGame): GameFormModel {
  return {
    name: game.name,
    category: game.category,
    players: { min: game.minPlayers, max: game.maxPlayers },
    playTime: game.playTime,
    rating: game.rating,
    price: game.price,
    purchasedAt: game.purchasedAt,
    tags: [...game.tags],
  };
}

// Mentés: az űrlapmodellből a szervernek küldött adat.
// Csak érvényes űrlapnál hívjuk, ezért a ! (nem null) itt biztonságos.
export function toNewGame(model: GameFormModel, lent: boolean): NewBoardGame {
  return {
    name: model.name.trim(),
    category: model.category,
    minPlayers: model.players.min!,
    maxPlayers: model.players.max!,
    playTime: model.playTime!,
    rating: model.rating,
    tags: model.tags,
    price: model.price!,
    purchasedAt: model.purchasedAt,
    lent,
  };
}
