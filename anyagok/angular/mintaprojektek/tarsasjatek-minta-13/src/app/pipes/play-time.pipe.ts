import { Pipe, PipeTransform } from '@angular/core';

// Percből olvasható szöveg: 45 → "45 perc", 60 → "1 óra", 75 → "1 óra 15 perc"
// Létrehozás: ng g pipe pipes/play-time
@Pipe({
  name: 'playTime',
})
export class PlayTimePipe implements PipeTransform {
  transform(minutes: number): string {
    const hours = Math.floor(minutes / 60);
    const rest = minutes % 60;
    if (hours === 0) {
      return `${rest} perc`;
    }
    if (rest === 0) {
      return `${hours} óra`;
    }
    return `${hours} óra ${rest} perc`;
  }
}
