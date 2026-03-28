import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { AuthService } from 'src/app/services/auth/auth.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html'
})
export class HeaderComponent {
  baseImageUrl = '../assets/images';
  isAuthenticated = false;
  submitted: boolean = false;
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessages: typeof AppMessages = AppMessages;

  constructor(private authService: AuthService, private router: Router) {}

  ngOnInit(): void {
    this.isAuthenticated = this.authService.isUserLoggedIn();
  }

  onSignOut() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
