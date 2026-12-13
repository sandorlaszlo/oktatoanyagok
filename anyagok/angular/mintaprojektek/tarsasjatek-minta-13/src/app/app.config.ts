import { ApplicationConfig, LOCALE_ID, provideBrowserGlobalErrorListeners } from '@angular/core';
import { registerLocaleData } from '@angular/common';
import localeHu from '@angular/common/locales/hu';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';

import { routes } from './app.routes';

// A magyar formátumok (dátum, szám, pénznem) betöltése
registerLocaleData(localeHu);

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    // withComponentInputBinding: az útvonal paraméterei (:id) @Input-ként érkeznek
    provideRouter(routes, withComponentInputBinding()),
    // A pipe-ok alapból magyarul formáznak: "2024. ápr. 18.", "3,9", "14 990 Ft"
    { provide: LOCALE_ID, useValue: 'hu' },
    // A HttpClient beállításai. Az Angular 22-ben nélküle is működik, de itt lehet majd
    // kiegészíteni (pl. interceptorral a bejelentkezéshez). Alapból a fetch API-t használja.
    provideHttpClient(),
  ]
};
