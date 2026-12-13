import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { EveningService } from '../../services/evening.service';

@Component({
  imports: [],
  selector: 'app-evening-panel',
  styleUrl: './evening-panel.css',
  // A „Játékestre” gomb a KÁRTYÁBAN van, ezért a panel magától nem frissülne
  changeDetection: ChangeDetectionStrategy.Eager,
  templateUrl: './evening-panel.html',
})
export class EveningPanel {
  // A sablon mindig a service-től kérdezi le az aktuális állapotot
  protected eveningService = inject(EveningService);
}
