import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, RouterStateSnapshot, UrlTree, provideRouter } from '@angular/router';
import { authGuard } from './auth.guard';
import { AuthService } from '../services/auth.service';

describe('authGuard', () => {
  // A guard egy függvény, amely inject()-et használ: injektálási környezetben kell hívni
  function runGuard(url: string) {
    return TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, { url } as RouterStateSnapshot),
    );
  }

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('bejelentkezve átengedi', () => {
    // Csak a guard által olvasott signalt cseréljük le
    TestBed.overrideProvider(AuthService, { useValue: { isLoggedIn: () => true } });
    expect(runGuard('/games/new')).toBe(true);
  });

  it('vendéget a belépésre irányít, a returnUrl-lel', () => {
    TestBed.overrideProvider(AuthService, { useValue: { isLoggedIn: () => false } });
    const result = runGuard('/games/new');
    expect(result).toBeInstanceOf(UrlTree);
    expect(result.toString()).toBe('/login?returnUrl=%2Fgames%2Fnew');
  });
});
