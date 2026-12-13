import { Component, Input, OnInit, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { BoardGame, NewBoardGame } from '../../models/board-game.model';
import { GameApiService } from '../../services/game-api.service';
import { GameService } from '../../services/game.service';
import { TAGS } from '../../data/games.data';
import { AutofocusDirective } from '../../directives/autofocus.directive';
import { maxItems, nameTakenValidator, playersRangeValidator } from '../../validators/game.validators';

// Reaktív űrlap: az űrlap szerkezete és szabályai a TypeScript kódban vannak,
// a sablon csak összeköti a mezőket a vezérlőkkel (formControlName).
@Component({
  imports: [ReactiveFormsModule, RouterLink, AutofocusDirective],
  selector: 'app-game-form-page',
  styleUrl: './game-form-page.css',
  templateUrl: './game-form-page.html',
})
export class GameFormPage implements OnInit {
  @Input() id?: string;

  private api = inject(GameApiService);
  protected gameService = inject(GameService);
  private router = inject(Router);
  // NonNullable: a reset() a kezdőértékre állít vissza, nem null-ra
  private fb = inject(NonNullableFormBuilder);

  protected readonly tags = TAGS;
  protected readonly maxTags = 3;

  protected editing = signal<BoardGame | null>(null);
  protected loading = signal(false);
  protected saving = signal(false);
  protected error = signal<string | null>(null);

  // Az űrlap modellje: minden mező egy FormControl, [kezdőérték, szinkron validátorok, aszinkron validátorok]
  protected form = this.fb.group({
    name: this.fb.control('', {
      validators: [Validators.required, Validators.minLength(2), Validators.maxLength(40)],
      asyncValidators: [nameTakenValidator(this.api, () => this.editing()?.id ?? null)],
      // Csak a mező elhagyásakor frissül és ellenőriz: így nem megy kérés minden leütésre
      updateOn: 'blur',
    }),
    category: ['', Validators.required],
    // Beágyazott csoport, saját (csoportszintű) validátorral
    players: this.fb.group(
      {
        min: [null as number | null, [Validators.required, Validators.min(1), Validators.max(20)]],
        max: [null as number | null, [Validators.required, Validators.min(1), Validators.max(20)]],
      },
      { validators: playersRangeValidator },
    ),
    playTime: [null as number | null, [Validators.required, Validators.min(5), Validators.max(600)]],
    rating: [3],
    price: [null as number | null, [Validators.required, Validators.min(0)]],
    purchasedAt: ['', Validators.required],
    tags: [[] as string[], maxItems(3)],
  });

  // Rövidítés a sablonhoz: name.errors helyett form.controls.name.errors
  protected get name() {
    return this.form.controls.name;
  }

  ngOnInit(): void {
    if (this.gameService.games().length === 0) {
      this.gameService.load();
    }
    if (this.id === undefined) {
      return;
    }
    this.loading.set(true);
    this.api.getById(Number(this.id)).subscribe({
      next: (game) => {
        this.editing.set(game);
        // A betöltött adatok az űrlapba: a setValue() minden mezőt vár, a patchValue() csak párat
        this.form.setValue({
          name: game.name,
          category: game.category,
          players: { min: game.minPlayers, max: game.maxPlayers },
          playTime: game.playTime,
          rating: game.rating,
          price: game.price,
          purchasedAt: game.purchasedAt,
          tags: [...game.tags],
        });
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.error.set(this.gameService.errorMessage(err));
        this.loading.set(false);
      },
    });
  }

  // A checkboxok a tags vezérlő értékét (egy tömböt) írják
  protected onTagChange(tag: string, checked: boolean): void {
    const tags = this.form.controls.tags;
    tags.setValue(checked ? [...tags.value, tag] : tags.value.filter((t) => t !== tag));
  }

  protected onSubmit(): void {
    if (this.form.invalid || this.form.pending) {
      // Minden mezőt „érintetté” tesz, így az összes hibaüzenet megjelenik
      this.form.markAllAsTouched();
      return;
    }
    // getRawValue(): az űrlap értéke, a típusa a form leírásából jön
    const v = this.form.getRawValue();
    const values: NewBoardGame = {
      name: v.name.trim(),
      category: v.category,
      minPlayers: v.players.min!,
      maxPlayers: v.players.max!,
      playTime: v.playTime!,
      rating: v.rating,
      tags: v.tags,
      price: v.price!,
      purchasedAt: v.purchasedAt,
      lent: this.editing()?.lent ?? false,
    };

    const editing = this.editing();
    const request = editing ? this.gameService.update(editing.id, values) : this.gameService.add(values);

    this.saving.set(true);
    this.error.set(null);
    request.subscribe({
      next: (saved) => this.router.navigate(['/games', saved.id]),
      error: (err: HttpErrorResponse) => {
        this.error.set(this.gameService.errorMessage(err));
        this.saving.set(false);
      },
    });
  }
}
