import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
  HttpStatusCode,
} from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AppMessages } from 'src/app/constants/app.messages';
import { ErrorHandlerService } from 'src/app/services/error/ErrorHandler.service';
import { ErrorModel } from 'src/app/shared/models/error/error.model';

@Injectable({ providedIn: 'root' })
export class HttpErrorInterceptor implements HttpInterceptor {
  readonly appMessages: typeof AppMessages = AppMessages;

  constructor(
    private router: Router,
    private errorDataService: ErrorHandlerService
  ) {}

  intercept(
    req: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {
    return next.handle(req).pipe(
      catchError((error) => {
        if (error instanceof HttpErrorResponse) {
          const errorData: ErrorModel = {
            statusCode: error.status,
            message: this.getErrorMessage(error.status),
            time: new Date().toISOString(),
            url: req.url,
          };
          this.errorDataService.setErrorData(errorData);
        }
        return throwError(() => error);
      })
    );
  }

  private getErrorMessage(statusCode: number): string {
    switch (statusCode) {
      case HttpStatusCode.BadRequest:
        return AppMessages.BAD_REQUEST_MESSAGE;
      case HttpStatusCode.Unauthorized:
        return AppMessages.UNAUTHORIZED_MESSAGE;
      case HttpStatusCode.Forbidden:
        return AppMessages.FORBIDDEN_MESSAGE;
      case HttpStatusCode.NotFound:
        return AppMessages.NOT_FOUND_MESSAGE;
      case HttpStatusCode.InternalServerError:
        return AppMessages.SERVER_ERROR_MESSAGE;
      default:
        return AppMessages.DEFAULT_ERROR_MESSAGE;
    }
  }
}
