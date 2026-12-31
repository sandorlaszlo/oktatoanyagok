import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EveningPanel } from '../../components/evening-panel/evening-panel';

// A játékest a GameService listájából veszi a játékokat. A lista egy httpResource,
// amely magától betöltődik, ezért itt már nem kell load()-ot hívni.
@Component({
  imports: [EveningPanel, RouterLink],
  selector: 'app-evening-page',
  styleUrl: './evening-page.css',
  templateUrl: './evening-page.html',
})
export class EveningPage {}
