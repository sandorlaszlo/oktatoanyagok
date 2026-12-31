// A szűrő állapota. Üres szöveg vagy null: erre a mezőre nincs szűrés.
export interface GameFilterModel {
  name: string;
  category: string;
  players: number | null; // ennyi fővel játszható
  maxTime: number | null; // legfeljebb ennyi perc
  onlyAvailable: boolean; // csak ami itthon van
}

export function emptyFilter(): GameFilterModel {
  return { name: '', category: '', players: null, maxTime: null, onlyAvailable: false };
}
