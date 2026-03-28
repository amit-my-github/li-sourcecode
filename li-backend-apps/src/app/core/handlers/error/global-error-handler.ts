import { HttpErrorResponse } from '@angular/common/http';
import { ErrorHandler, Injectable, Injector } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ErrorHandlerService } from 'src/app/services/error/ErrorHandler.service';

@Injectable({ providedIn: 'root' })
export class GlobalErrorHandler implements ErrorHandler {
  constructor(
    private injector: Injector,
    private errorDataService: ErrorHandlerService
  ) { }

  handleError(error: Error | HttpErrorResponse): void {
    const toastr = this.injector.get(ToastrService);

    if (error instanceof HttpErrorResponse) {
      if (!navigator.onLine) {
        toastr.info('No internet connection!');
      }
      if (!this.errorDataService.isNavigatingFromError()) {
        toastr.error(error.error);
      }
    } else {
      toastr.error(error.message);
    }
  }
}
