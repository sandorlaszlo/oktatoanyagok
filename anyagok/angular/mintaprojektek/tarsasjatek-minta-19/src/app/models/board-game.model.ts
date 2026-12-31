// Egy társasjáték adatai. Interface: csak a szerkezetet írja le, kódot nem tartalmaz.
export interface BoardGame {
  id: number;
  name: string;
  category: string;
  minPlayers: number;
  maxPlayers: number;
  playTime: number; // perc
  rating: number; // 1–5
  tags: string[];
  lent: boolean; // kölcsön van-e adva
  price: number; // vételár forintban
  purchasedAt: string; // vásárlás napja, ÉÉÉÉ-HH-NN formában
}

// Új játék küldésekor még nincs id: azt a szerver adja
export type NewBoardGame = Omit<BoardGame, 'id'>;
