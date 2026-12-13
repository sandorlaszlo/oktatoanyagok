// Az űrlap adatai. Nem ugyanaz, mint a BoardGame: nincs id és lent mező,
// a számok pedig lehetnek null-ok (üres mező), amíg a felhasználó ki nem tölti őket.
export interface GameFormModel {
  name: string;
  category: string;
  minPlayers: number | null;
  maxPlayers: number | null;
  playTime: number | null;
  rating: number;
  tags: string[];
}
