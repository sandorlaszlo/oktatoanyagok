import { AbstractControl, AsyncValidatorFn, ValidationErrors, ValidatorFn } from '@angular/forms';
import { Observable, catchError, map, of } from 'rxjs';
import { GameApiService } from '../services/game-api.service';

// 1. Csoportszintű validátor: két mező összefüggése.
// A FormGroup-ra kerül, ezért a teljes csoportot kapja, és abból olvassa ki a min és max mezőt.
export function playersRangeValidator(group: AbstractControl): ValidationErrors | null {
  const min = group.get('min')?.value;
  const max = group.get('max')?.value;
  if (min !== null && max !== null && max < min) {
    return { playersRange: true };
  }
  return null;
}

// 2. Paraméteres validátor: egy függvény, amely validátort ad vissza.
// Használat: maxItems(3) – a tömb legfeljebb 3 elemű lehet.
export function maxItems(max: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const items = control.value as string[];
    if (items.length > max) {
      return { maxItems: { max: max, actual: items.length } };
    }
    return null;
  };
}

// 3. Aszinkron validátor: a szervertől kérdezi meg, foglalt-e a név.
// Observable-t ad vissza; amíg nem jön válasz, a mező állapota PENDING.
// exceptId: szerkesztésnél a saját id, mert a saját neve nem számít foglaltnak.
export function nameTakenValidator(api: GameApiService, exceptId: () => number | null): AsyncValidatorFn {
  return (control: AbstractControl): Observable<ValidationErrors | null> => {
    const name = (control.value as string).trim().toLowerCase();
    return api.findByName(name).pipe(
      // A szerver részletre is talál (pl. "an" → Catan, Hanabi): itt a pontos egyezést nézzük
      map((games) => games.some((g) => g.name.toLowerCase() === name && g.id !== exceptId())),
      map((taken) => (taken ? { nameTaken: true } : null)),
      // Ha a szerver nem érhető el, ne akadályozza az űrlapot (a mentésnél úgyis kiderül)
      catchError(() => of(null)),
    );
  };
}
