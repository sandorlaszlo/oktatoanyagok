import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { EveningService } from './services/evening.service';

@Component({
  // RouterOutlet: ide kerül az aktuális oldal; RouterLink: linkek oldal-újratöltés nélkül
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = 'Társasjáték-gyűjtemény';

  // A menüben a játékest darabszáma látszik
  protected eveningService = inject(EveningService);
}
