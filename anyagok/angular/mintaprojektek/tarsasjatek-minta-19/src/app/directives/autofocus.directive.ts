import { AfterViewInit, Directive, ElementRef, inject } from '@angular/core';

// Az elem, amelyre ráteszik (pl. egy <input appAutofocus>), megjelenéskor megkapja a fókuszt.
// Létrehozás: ng g directive directives/autofocus
@Directive({
  selector: '[appAutofocus]',
})
export class AutofocusDirective implements AfterViewInit {
  // Az ElementRef a HTML elemre mutat, amelyen a direktíva van
  private element = inject<ElementRef<HTMLElement>>(ElementRef);

  ngAfterViewInit(): void {
    this.element.nativeElement.focus();
  }
}
