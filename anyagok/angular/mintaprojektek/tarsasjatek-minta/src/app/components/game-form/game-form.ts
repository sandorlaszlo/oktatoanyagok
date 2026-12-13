import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { GameService } from '../../services/game.service';
import { GameFormService } from '../../services/game-form.service';
import { TAGS } from '../../data/games.data';

@Component({
  imports: [FormsModule],
  selector: 'app-game-form',
  styleUrl: './game-form.css',
  // A „Szerkesztés” gomb a kártyán van: OnPush mellett az űrlap nem nyílna ki
  changeDetection: ChangeDetectionStrategy.Eager,
  templateUrl: './game-form.html',
})
export class GameForm {
  private gameService = inject(GameService);

  // Az űrlap állapota a service-ben van. Nem private, mert a sablon is használja.
  protected formService = inject(GameFormService);

  protected categories: string[] = this.gameService.getCategories();
  protected readonly tags = TAGS;
  protected readonly maxTags = 3;

  protected toggleForm(): void {
    if (this.formService.isOpen) {
      this.formService.close();
    } else {
      this.formService.openNew();
    }
  }

  // Szerkesztésnél a saját neve nem számít foglaltnak
  protected isNameTaken(): boolean {
    return this.gameService.isNameTaken(this.formService.data.name, this.formService.editing);
  }

  protected playersInvalid(): boolean {
    const data = this.formService.data;
    return data.minPlayers !== null && data.maxPlayers !== null && data.maxPlayers < data.minPlayers;
  }

  protected onTagChange(tag: string, checked: boolean): void {
    const data = this.formService.data;
    if (checked) {
      data.tags = [...data.tags, tag];
    } else {
      data.tags = data.tags.filter((t) => t !== tag);
    }
  }

  protected onSubmit(form: NgForm): void {
    if (form.invalid || this.isNameTaken() || this.playersInvalid()) {
      return;
    }
    const data = this.formService.data;
    const editing = this.formService.editing;

    // Az űrlap mezői a BoardGame formájában
    const values = {
      name: data.name.trim(),
      category: data.category,
      minPlayers: data.minPlayers!,
      maxPlayers: data.maxPlayers!,
      playTime: data.playTime!,
      rating: data.rating,
      tags: data.tags,
    };

    if (editing) {
      // UPDATE
      this.gameService.update(editing, values);
      this.formService.message = `${values.name} módosítva.`;
    } else {
      // CREATE: a values mezői (spread) + id és lent
      this.gameService.add({ ...values, id: 0, lent: false });
      this.formService.message = `${values.name} felvéve a gyűjteménybe.`;
    }

    // Bezárás: az @if miatt az űrlap eltűnik, következő megnyitáskor újra „érintetlen”
    this.formService.close();
  }
}
