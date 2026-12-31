import { Routes } from '@angular/router';
import { GameListPage } from './pages/game-list-page/game-list-page';
import { GameDetailsPage } from './pages/game-details-page/game-details-page';
import { EveningPage } from './pages/evening-page/evening-page';
import { NotFoundPage } from './pages/not-found-page/not-found-page';
import { LoginPage } from './pages/login-page/login-page';
import { authGuard } from './guards/auth.guard';

// Az útvonalak. A sorrend számít: az első illeszkedő nyer.
export const routes: Routes = [
  // Üres cím: átirányítás a listára
  { path: '', redirectTo: 'games', pathMatch: 'full' },
  { path: 'games', component: GameListPage, title: 'Játékok' },
  // A 'games/new' a 'games/:id' ELŐTT legyen, különben a 'new' szót id-nek venné
  {
    path: 'games/new',
    // Lusta betöltés: az űrlap kódja csak akkor töltődik le, amikor először kell
    loadComponent: () => import('./pages/game-form-page/game-form-page').then((m) => m.GameFormPage),
    // Csak bejelentkezve; különben a guard a /login oldalra irányít
    canActivate: [authGuard],
    title: 'Új játék',
  },
  { path: 'games/:id', component: GameDetailsPage, title: 'Játék adatai' },
  {
    path: 'games/:id/edit',
    loadComponent: () => import('./pages/game-form-page/game-form-page').then((m) => m.GameFormPage),
    canActivate: [authGuard],
    title: 'Játék szerkesztése',
  },
  { path: 'evening', component: EveningPage, title: 'Játékest' },
  { path: 'login', component: LoginPage, title: 'Bejelentkezés' },
  // Minden más cím: 404 oldal (ez legyen az utolsó)
  { path: '**', component: NotFoundPage, title: 'Nincs ilyen oldal' },
];
