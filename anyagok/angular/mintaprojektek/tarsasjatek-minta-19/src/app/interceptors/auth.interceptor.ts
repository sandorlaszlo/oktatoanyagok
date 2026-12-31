import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { API_URL } from '../api.config';

// Minden HttpClient-es kérés (a httpResource-é is) átmegy ezen a függvényen.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const token = auth.token();

  // A tokent csak a saját API-nknak küldjük, más címre soha
  const ownApi = req.url.startsWith(API_URL);

  // A kérés nem módosítható: a clone() egy másolatot készít az új fejléccel
  const authReq = token && ownApi ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req;

  return next(authReq).pipe(
    catchError((err: HttpErrorResponse) => {
      // 401 egy tokennel küldött kérésre: a token már nem érvényes (pl. kijelentkezett
      // egy másik lapon, vagy törölték). Kijelentkeztetjük, és a belépésre küldjük.
      if (err.status === 401 && token && ownApi) {
        auth.clear();
        router.navigate(['/login'], { queryParams: { returnUrl: router.url } });
      }
      // A hibát továbbadjuk: a hívó (pl. az űrlap) is értesüljön róla
      return throwError(() => err);
    }),
  );
};
