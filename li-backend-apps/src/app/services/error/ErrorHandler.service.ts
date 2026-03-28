import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject } from 'rxjs';
import { LocalService } from 'src/app/core/local/local.service';
import { ErrorModel } from 'src/app/shared/models/error/error.model';

@Injectable({
  providedIn: 'root',
})
export class ErrorHandlerService {
  private errorData = new BehaviorSubject<ErrorModel | null>(null);
  private isNavigatingFromErrorPage = false;

  constructor(private router: Router, private localService: LocalService) {}

  setErrorData(data: ErrorModel) {
    this.isNavigatingFromErrorPage = true;
    this.errorData.next(data);
    this.localService.saveData('errorData', JSON.stringify(data));
    this.router.navigate(['/error']);
  }

  isNavigatingFromError() {
    return this.isNavigatingFromErrorPage;
  }
}
