import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserStore } from '../services/user-store';

export const appGuard: CanActivateFn = (route, state) => {
  const userStore = inject(UserStore);
  const router = inject(Router);
  const tokens = userStore.getTokens();

  if (!tokens?.accessToken || tokens.isTokenExpired) {
    router.navigate(['/identity', 'login'], { queryParams: { ReturnUrl: state.url } });
    return false;
  }

  return true;
};
