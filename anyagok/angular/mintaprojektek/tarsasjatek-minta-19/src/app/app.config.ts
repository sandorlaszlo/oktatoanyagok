import { ApplicationConfig, LOCALE_ID, provideBrowserGlobalErrorListeners } from '@angular/core';
import { registerLocaleData } from '@angular/common';
import localeHu from '@angular/common/locales/hu';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { routes } from './app.routes';
import { authInterceptor } from './interceptors/auth.interceptor';

// A magyar formátumok (dátum, szám, pénznem) betöltése
registerLocaleData(localeHu);

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    // withComponentInputBinding: az útvonal paraméterei (:id) @Input-ként érkeznek
    provideRouter(routes, withComponentInputBinding()),
    // A pipe-ok alapból magyarul formáznak: "2024. ápr. 18.", "3,9", "14 990 Ft"
    { provide: LOCALE_ID, useValue: 'hu' },
    // A HttpClient beállításai: minden kérés átmegy az authInterceptoron (token, 401)
    provideHttpClient(withInterceptors([authInterceptor])),
  ]
};
