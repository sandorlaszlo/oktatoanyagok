import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GameFilterModel, emptyFilter } from '../../models/game-filter.model';

@Component({
  // Az ngModel a FormsModule része, ezért be kell importálni
  imports: [FormsModule],
  selector: 'app-game-filter',
  styleUrl: './game-filter.css',
  templateUrl: './game-filter.html',
})
export class GameFilter {
  @Input({ required: true }) categories!: string[];
  @Output() filterChanged = new EventEmitter<GameFilterModel>();

  // Az űrlap mezői ehhez az objektumhoz vannak kötve [(ngModel)]-lel
  protected filter: GameFilterModel = emptyFilter();

  protected readonly timeOptions = [15, 30, 45, 60, 90];

  protected onSearch(): void {
    // Másolatot küldünk: a szülő ne ugyanazt az objektumot kapja, amit a mezők írnak
    this.filterChanged.emit({ ...this.filter });
  }

  protected onClear(): void {
    this.filter = emptyFilter();
    this.filterChanged.emit({ ...this.filter });
  }
}
