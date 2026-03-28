import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { ErrorHandler } from '@angular/core';

import { GlobalErrorHandler } from './handlers/error/global-error-handler';
import { AuthorizationInterceptor } from './interceptors/auth/authorization.interceptor';
import { HttpErrorInterceptor } from './interceptors/error/http-error.interceptor';

export const interceptorProviders = [
  {
    provide: HTTP_INTERCEPTORS,
    useClass: AuthorizationInterceptor,
    multi: true,
  },
  {
    provide: HTTP_INTERCEPTORS,
    useClass: HttpErrorInterceptor,
    multi: true,
  },
  {
    provide: ErrorHandler,
    useClass: GlobalErrorHandler,
  },
];
