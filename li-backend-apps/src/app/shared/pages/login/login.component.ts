import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from 'src/app/services/auth/auth.service';
import { AppMessages } from 'src/app/constants/app.messages';
import { AppConstants } from 'src/app/constants/app.constants';
import { Subscription } from 'rxjs';
import { AppRegex } from 'src/app/constants/app.regex';
import { LocalService } from 'src/app/core/local/local.service';
import { NgxSpinnerService } from 'ngx-spinner';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss'],
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup;
  submitted = false;
  logoImagePath: string;
  private subscriptions = new Subscription();
  readonly appMessages: typeof AppMessages = AppMessages;
  readonly appConstants: typeof AppConstants = AppConstants;

  constructor(
    private authService: AuthService,
    private router: Router,
    private fb: FormBuilder,
    private localService: LocalService,
    private spinner: NgxSpinnerService
  ) {
    this.logoImagePath =
      '../../../../assets/images/brand/legalintelligence-logo.svg';
    this.loginForm = this.fb.group({
      email: [
        '',
        [
          Validators.required,
          Validators.email,
          Validators.maxLength(100),
          Validators.pattern(AppRegex.EMAIL_REGEX),
        ],
      ],
      password: ['', [Validators.required]],
    });
  }

  ngOnInit(): void {
    const intendedRoute = this.localService.getData('intendedRoute');
    if (intendedRoute) {
      this.router.navigateByUrl(intendedRoute);
      this.localService.removeData('intendedRoute');
    }
  }

  ngOnDestroy() {
    this.subscriptions.unsubscribe();
  }

  onLogin(): void {
    this.submitted = true;
    if (this.loginForm.valid) {
      this.spinner.show();
      const email = this.loginForm.get('email')?.value.trim();
      const password = this.loginForm.get('password')?.value.trim();

      const loginSubscription = this.authService
        .authLogin({ email, password })
        .subscribe({
          next: (response) => {
            if (response) {
              this.router.navigate(['/backoffice/publishers']);
            }
          },
          complete: () => {
            this.spinner.hide();
          },
        });
      this.subscriptions.add(loginSubscription);
    }
  }
}
