import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from '../services/auth';

export const roleGuard: CanActivateFn = (route, state) => {

  const auth = inject(Auth);
  const router = inject(Router);

  const userRole = auth.getUserRole();
  const expectedRole = route.data['role'];

  if (userRole === expectedRole) {
    return true;
  }

  if (!userRole) {
    router.navigate(['/login']);
  }
  else {
    router.navigate(['/unauthorized']);
  }

  return false;
};
