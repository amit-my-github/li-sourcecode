import { inject } from '@angular/core';
import {
  ActivatedRouteSnapshot,
  CanActivateFn,
  Router,
  RouterStateSnapshot,
  UrlTree,
} from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Observable } from 'rxjs';
import { AppMessages } from 'src/app/constants/app.messages';
import { AuthService } from 'src/app/services/auth/auth.service';
import { LocalService } from '../local/local.service';

export const authGuard: CanActivateFn = (
  route: ActivatedRouteSnapshot,
  state: RouterStateSnapshot
):
  | boolean
  | UrlTree
  | Promise<boolean | UrlTree>
  | Observable<boolean | UrlTree> => {
  const authService: AuthService = inject(AuthService);
  const router: Router = inject(Router);
  const toastr: ToastrService = inject(ToastrService);
  const localService: LocalService = inject(LocalService);
  if (authService.isUserLoggedIn()) {
    localService.saveData('intendedRoute', state.url);
    if (authService.isSessionExpired()) {
      localService.removeData('intendedRoute');
      toastr.warning(AppMessages.SESSION_EXPIRED_MESSAGE);
      return router.navigate(['login'], {
        queryParams: { return: route.url },
      });
    }
    return true;
  } else {
    toastr.warning(AppMessages.PAGE_ACCESS_MESSAGE);
    localService.saveData('intendedRoute', state.url);
    return router.navigate(['login'], {
      queryParams: { return: route.url },
    });
  }
};
