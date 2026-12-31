import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { EveningService } from './services/evening.service';
import { AuthService } from './services/auth.service';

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

  // A menü jobb oldalán a bejelentkezett felhasználó, vagy a belépés linkje
  protected auth = inject(AuthService);
  private router = inject(Router);

  protected onLogout(): void {
    this.auth.logout().subscribe({
      complete: () => this.router.navigate(['/games']),
      error: () => this.router.navigate(['/games']),
    });
  }
}
