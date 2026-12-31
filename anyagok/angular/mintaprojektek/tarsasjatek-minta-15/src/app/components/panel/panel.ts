import { Component, Input } from '@angular/core';

// Keret más tartalomhoz: a címet bemenetként kapja, a tartalmat a szülő sablonjából
@Component({
  imports: [],
  selector: 'app-panel',
  styleUrl: './panel.css',
  templateUrl: './panel.html',
})
export class Panel {
  @Input({ required: true }) heading!: string;
}
