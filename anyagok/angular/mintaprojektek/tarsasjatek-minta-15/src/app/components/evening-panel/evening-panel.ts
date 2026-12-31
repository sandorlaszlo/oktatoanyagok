import { Component, inject } from '@angular/core';
import { UpperCasePipe } from '@angular/common';
import { EveningService } from '../../services/evening.service';
import { PlayTimePipe } from '../../pipes/play-time.pipe';
import { Panel } from '../panel/panel';
import { Stopwatch } from '../stopwatch/stopwatch';

@Component({
  imports: [UpperCasePipe, PlayTimePipe, Panel, Stopwatch],
  selector: 'app-evening-panel',
  styleUrl: './evening-panel.css',
  templateUrl: './evening-panel.html',
})
export class EveningPanel {
  // A sablon mindig a service-től kérdezi le az aktuális állapotot
  protected eveningService = inject(EveningService);
}
