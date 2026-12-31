import { Component, computed, inject, input, linkedSignal, numberAttribute } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { rxResource } from '@angular/core/rxjs-interop';
import { CurrencyPipe } from '@angular/common';
import { FieldTree, FormField, FormRoot, form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { BoardGame } from '../../models/board-game.model';
import { GameApiService } from '../../services/game-api.service';
import { GameService } from '../../services/game.service';
import { TAGS } from '../../data/games.data';
import { AutofocusDirective } from '../../directives/autofocus.directive';
import { PlayTimePipe } from '../../pipes/play-time.pipe';
import { PlayersPipe } from '../../pipes/players.pipe';
import { GameFormModel, emptyGameForm, toGameForm, toNewGame } from '../../forms/game-form.model';
import { MAX_TAGS, gameFormSchema } from '../../forms/game-form.schema';
import { serverErrors } from '../../forms/server-errors';

// Az API kulcsai (a GameRequest szabályainak nevei) és az űrlap mezői
function apiFields(f: FieldTree<GameFormModel>): Record<string, FieldTree<unknown>> {
  return {
    name: f.name,
    category: f.category,
    minPlayers: f.players.min,
    maxPlayers: f.players.max,
    playTime: f.playTime,
    rating: f.rating,
    tags: f.tags,
    price: f.price,
    purchasedAt: f.purchasedAt,
  };
}

// Signal Forms: az űrlap egy signal (a modell) köré épül. A mezők állapota
// (érték, hibák, érintett-e) is signal, és a szabályok egy sémában vannak.
@Component({
  imports: [FormField, FormRoot, RouterLink, AutofocusDirective, CurrencyPipe, PlayTimePipe, PlayersPipe],
  selector: 'app-game-form-page',
  styleUrl: './game-form-page.css',
  templateUrl: './game-form-page.html',
})
export class GameFormPage {
  // /games/new: nincs id → undefined; /games/3/edit: 3
  readonly id = input(undefined, {
    transform: (value: string | undefined) => (value ? numberAttribute(value) : undefined),
  });

  private api = inject(GameApiService);
  protected gameService = inject(GameService);
  private router = inject(Router);

  protected readonly tags = TAGS;
  protected readonly maxTags = MAX_TAGS;

  // Szerkesztéskor a játék betöltése (14. rész)
  protected editingResource = rxResource({
    params: () => this.id(),
    stream: ({ params }) => this.api.getById(params),
  });

  protected editing = computed<BoardGame | null>(() =>
    this.editingResource.hasValue() ? (this.editingResource.value() ?? null) : null,
  );
  protected loading = this.editingResource.isLoading;
  protected loadError = computed(() => {
    const err = this.editingResource.error();
    return err ? this.gameService.errorMessage(err as HttpErrorResponse) : null;
  });

  // 1. A modell: egy írható signal. linkedSignal: az értéke az editing()-ből számolódik
  // (új játéknál üres űrlap), de közben írható is. Ha az editing() változik, újraszámolódik.
  protected model = linkedSignal(() => {
    const game = this.editing();
    return game ? toGameForm(game) : emptyGameForm();
  });

  // 2. Az űrlap: a modell + a szabályok (séma) + mi történjen küldéskor
  protected gameForm = form(this.model, gameFormSchema(() => this.editing()?.id ?? null), {
    submission: {
      // Csak érvényes űrlapnál fut le. A Promise végéig a submitting() igaz.
      // Az action paramétere maga az űrlap (f), így nem kell a this.gameForm-ra hivatkozni
      action: async (f) => {
        const values = toNewGame(this.model(), this.editing()?.lent ?? false);
        const editing = this.editing();
        const request = editing ? this.gameService.update(editing.id, values) : this.gameService.add(values);
        try {
          const saved = await firstValueFrom(request);
          this.router.navigate(['/games', saved.id]);
          return null;
        } catch (err) {
          // 422: a Laravel mezőnkénti hibái a megfelelő mezőhöz kerülnek, más hiba a gyökérmezőre
          const httpError = err as HttpErrorResponse;
          return serverErrors(httpError, f, apiFields(f), this.gameService.errorMessage(httpError));
        }
      },
    },
  });

  // Az előnézethez nem kell toSignal(): a modell maga is signal
  protected preview = computed(() => {
    const m = this.model();
    return {
      name: m.name.trim() || 'Névtelen játék',
      category: m.category || 'nincs kategória',
      min: m.players.min,
      max: m.players.max,
      playTime: m.playTime,
      price: m.price,
    };
  });

  // A checkboxok a tags mező értékét (egy tömböt) írják
  protected onTagChange(tag: string, checked: boolean): void {
    this.gameForm.tags().value.update((tags) => (checked ? [...tags, tag] : tags.filter((t) => t !== tag)));
  }
}
