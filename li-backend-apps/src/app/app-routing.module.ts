import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { ErrorComponent } from './shared/pages/error/error.component';
import { LoginComponent } from './shared/pages/login/login.component';
import { AppConstants } from './constants/app.constants';

const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full',
  },
  {
    path: 'login',
    component: LoginComponent,
  },
  {
    path: 'content/manager',
    loadChildren: () => import('./modules/content/content.module').then(m => m.ContentModule),
    canActivate: [authGuard],
  },
  {
    path: 'backoffice',
    loadChildren: () => import('./modules/backoffice/backoffice.module').then(m => m.BackofficeModule),
    canActivate: [authGuard],
    data: { breadcrumb: AppConstants.BACK_OFFICE }
  },
  {
    path: 'error',
    component: ErrorComponent
  },
  {
    path: '**',
    component: ErrorComponent,
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}
