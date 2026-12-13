import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EveningPanel } from '../../components/evening-panel/evening-panel';
import { GameService } from '../../services/game.service';

@Component({
  imports: [EveningPanel, RouterLink],
  selector: 'app-evening-page',
  styleUrl: './evening-page.css',
  templateUrl: './evening-page.html',
})
export class EveningPage implements OnInit {
  private gameService = inject(GameService);

  // A játékest a GameService listájából veszi a játékokat, ezért az kell hozzá
  ngOnInit(): void {
    this.gameService.load();
  }
}
