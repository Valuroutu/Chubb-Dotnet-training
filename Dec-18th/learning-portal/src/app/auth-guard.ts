import { CanActivateFn, Router } from '@angular/router';
import { Auth } from './auth';
import { inject } from '@angular/core/primitives/di';

export const authGuard: CanActivateFn = (route, state) => {
  const auth=inject(Auth); 

  if(auth.checkLoggedIn())
    return true;
  const router=inject(Router);
  return router.createUrlTree(['/login']);
};
