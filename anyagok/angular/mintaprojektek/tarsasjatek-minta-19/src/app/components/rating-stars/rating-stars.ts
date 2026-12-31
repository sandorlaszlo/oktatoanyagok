import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';

// Csillagok az értékeléshez. A csillag-szöveget nem minden frissítéskor számolja,
// hanem csak akkor, ha a bemenet megváltozott (ngOnChanges).
@Component({
  imports: [],
  selector: 'app-rating-stars',
  styleUrl: './rating-stars.css',
  templateUrl: './rating-stars.html',
})
export class RatingStars implements OnChanges {
  @Input({ required: true }) rating!: number;
  @Input() max = 5;

  protected stars = '';

  // Az első lefutás az első megjelenés előtt van, utána minden @Input-változáskor
  ngOnChanges(changes: SimpleChanges): void {
    const change = changes['rating'];
    if (change && !change.firstChange) {
      console.log(`Értékelés: ${change.previousValue} → ${change.currentValue}`);
    }
    this.stars = '★'.repeat(this.rating) + '☆'.repeat(this.max - this.rating);
  }
}
