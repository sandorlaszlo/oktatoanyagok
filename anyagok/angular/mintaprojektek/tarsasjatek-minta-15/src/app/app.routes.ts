import { Routes } from '@angular/router';
import { GameListPage } from './pages/game-list-page/game-list-page';
import { GameDetailsPage } from './pages/game-details-page/game-details-page';
import { EveningPage } from './pages/evening-page/evening-page';
import { NotFoundPage } from './pages/not-found-page/not-found-page';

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
    title: 'Új játék',
  },
  { path: 'games/:id', component: GameDetailsPage, title: 'Játék adatai' },
  {
    path: 'games/:id/edit',
    loadComponent: () => import('./pages/game-form-page/game-form-page').then((m) => m.GameFormPage),
    title: 'Játék szerkesztése',
  },
  { path: 'evening', component: EveningPage, title: 'Játékest' },
  // Minden más cím: 404 oldal (ez legyen az utolsó)
  { path: '**', component: NotFoundPage, title: 'Nincs ilyen oldal' },
];
