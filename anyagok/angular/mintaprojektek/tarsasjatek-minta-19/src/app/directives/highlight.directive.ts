import { Directive, Input } from '@angular/core';

// Kiemelés: ha a bemenet igaz, keretet és címet (tooltipet) tesz az elemre.
// A host objektum ugyanazokat a kötéseket írja le, mintha az elemen lennének.
@Directive({
  selector: '[appHighlight]',
  host: {
    '[class.ring-2]': 'appHighlight',
    '[class.ring-amber-400]': 'appHighlight',
    '[attr.title]': "appHighlight ? 'Kedvenc játék' : null",
  },
})
export class HighlightDirective {
  // A bemenet neve megegyezik a selectorral: [appHighlight]="feltétel"
  @Input() appHighlight = false;
}
