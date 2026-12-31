import { Pipe, PipeTransform } from '@angular/core';

// Játékosszám két számból. A második érték a pipe paramétere:
// {{ game.minPlayers | players: game.maxPlayers }} → "3–4 fő" vagy "2 fő"
@Pipe({
  name: 'players',
})
export class PlayersPipe implements PipeTransform {
  transform(min: number, max: number): string {
    if (min === max) {
      return `${min} fő`;
    }
    return `${min}–${max} fő`;
  }
}
