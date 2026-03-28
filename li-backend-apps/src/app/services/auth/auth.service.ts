import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  BehaviorSubject,
  EMPTY,
  Observable,
  catchError,
  switchMap,
  tap,
  throwError,
} from 'rxjs';
import { BaseapiService } from 'src/app/services/base';
import { environment } from 'src/environments/environment';
import { ILogin } from 'src/app/shared/models/auth/login.interface';
import { LocalService } from 'src/app/core/local/local.service';
import { ToastrService } from 'ngx-toastr';
import { AppMessages } from 'src/app/constants/app.messages';
import { Login } from 'src/app/shared/models/auth/login';

@Injectable({
  providedIn: 'root',
})
export class AuthService extends BaseapiService<ILogin> {
  user = new BehaviorSubject<Login | null>(null);
  private tokenExpirationTimer: any;

  constructor(
    protected override http: HttpClient,
    private localService: LocalService,
    private toastrService: ToastrService
  ) {
    super({ baseUrl: environment.apiBaseUrl, endpoint: 'user' });
  }

  getSignedInUserData() {
    let data = this.localService.getData('userData');
    if (data) {
      const signedInUser: {
        accessToken: string;
        token_type: string;
        expiresIn: Date;
      } = JSON.parse(data);
      return signedInUser;
    }
    return null;
  }

  authLogin({
    email,
    password,
  }: {
    email: string;
    password: string;
  }): Observable<ILogin> {
    return this.getUsers().pipe(
      switchMap((data: any) => {
        if (data.email === email && data.password === password) {
          return this.getAccessToken().pipe(
            tap((resData: any) => {
              const accessToken = resData.accessToken;
              const expiresIn = +resData.expiresIn;
              this.setAuthentication(accessToken, expiresIn);
            })
          );
        } else {
          this.toastrService.warning(AppMessages.USERNAME_PASSWORD_INCORRECT);
          return throwError(
            () => new Error(AppMessages.USERNAME_PASSWORD_INCORRECT)
          );
        }
      }),
      catchError(() => {
        return EMPTY;
      })
    );
  }

  autoLogin() {
    const signedInUser = this.getSignedInUserData();
    if (!signedInUser) {
      return;
    }
    const currentUser = this.getCurrentUserData(signedInUser);
    if (currentUser.token) {
      this.user.next(currentUser);
      const expirationDuration =
        new Date(signedInUser.expiresIn).getTime() - new Date().getTime();
      this.autoLogout(expirationDuration);
    }
  }

  isUserLoggedIn(): boolean {
    const signedInUser = this.getSignedInUserData();
    if (!signedInUser) {
      return false;
    }
    const currentUser = this.getCurrentUserData(signedInUser);
    if (!currentUser) {
      return false;
    }
    const expirationDuration =
      new Date(signedInUser.expiresIn).getTime() - new Date().getTime();
    return currentUser.token !== '' && expirationDuration > 0;
  }

  isSessionExpired(): boolean {
    const userData = this.localService.getData('userData');
    if (userData) {
      const currentDatetime = new Date().toISOString();
      const userDataObject = JSON.parse(userData);
      return currentDatetime > new Date(userDataObject.expiresIn).toISOString();
    }
    return true;
  }

  logout() {
    this.user.next(null);
    this.localService.removeData('userData');
    this.localService.removeData('intendedRoute');
    this.localService.removeData('errorData');
    if (this.tokenExpirationTimer) {
      clearTimeout(this.tokenExpirationTimer);
    }
    this.tokenExpirationTimer = null;
  }

  getToken(): string | null {
    const signedInUser = this.getSignedInUserData();
    if (signedInUser && this.isUserLoggedIn() && !this.isSessionExpired()) {
      return signedInUser.accessToken;
    }
    return null;
  }

  private getCurrentUserData(signedInUser: ILogin) {
    return new Login(
      signedInUser.accessToken,
      new Date(signedInUser.expiresIn)
    );
  }

  private setAuthentication(accessToken: string, expiresIn: number) {
    const expirationDate = new Date(new Date().getTime() + expiresIn * 1000);
    const user = new Login(accessToken, expirationDate);
    this.user.next(user);
    this.autoLogout(expiresIn * 1000);
    this.localService.saveData('userData', JSON.stringify(user));
  }

  private autoLogout(expirationDuration: number) {
    this.tokenExpirationTimer = setTimeout(() => {
      this.logout();
    }, expirationDuration);
  }

  private getUsers(): Observable<any> {
    return this.http.get(`${environment.apiBaseUrl}/user`);
  }

  private getAccessToken(): Observable<any> {
    return this.http.get(`${environment.apiBaseUrl}/token`);
  }
}
