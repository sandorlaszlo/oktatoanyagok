import { Component, inject, input, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { FormField, FormRoot, email, form, required } from '@angular/forms/signals';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../services/auth.service';
import { GameService } from '../../services/game.service';
import { serverErrors } from '../../forms/server-errors';
import { AutofocusDirective } from '../../directives/autofocus.directive';

@Component({
  imports: [FormField, FormRoot, AutofocusDirective],
  selector: 'app-login-page',
  styleUrl: './login-page.css',
  templateUrl: './login-page.html',
})
export class LoginPage {
  // /login?returnUrl=/games/new – a query paraméter is bemenetként érkezik
  readonly returnUrl = input<string>();

  private auth = inject(AuthService);
  private gameService = inject(GameService);
  private router = inject(Router);

  protected model = signal({ email: '', password: '' });

  protected loginForm = form(
    this.model,
    (f) => {
      required(f.email, { message: 'Add meg az e-mail-címet.' });
      email(f.email, { message: 'Ez nem e-mail-cím.' });
      required(f.password, { message: 'Add meg a jelszót.' });
    },
    {
      submission: {
        action: async (f) => {
          const { email, password } = this.model();
          try {
            await firstValueFrom(this.auth.login(email, password));
            this.router.navigateByUrl(this.returnUrl() ?? '/games');
            return null;
          } catch (err) {
            const httpError = err as HttpErrorResponse;
            if (httpError.status === 401) {
              return { kind: 'login', message: 'Hibás e-mail-cím vagy jelszó.' };
            }
            const fields = { email: f.email, password: f.password };
            return serverErrors(httpError, f, fields, this.gameService.errorMessage(httpError));
          }
        },
      },
    },
  );
}
