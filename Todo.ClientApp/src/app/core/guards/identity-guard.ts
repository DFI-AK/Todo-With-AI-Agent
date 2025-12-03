import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserStore } from '../services/user-store';

export const identityGuard: CanActivateFn = (route, state) => {
  const userStore = inject(UserStore);
  const router = inject(Router);
  const tokens = userStore.getTokens();

  if (tokens)
    if (!tokens.isTokenExpired) {
      router.navigate(['/']);
      return false;
    }

  return true;
};
