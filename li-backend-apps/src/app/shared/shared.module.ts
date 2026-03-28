import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AlertComponent } from './pages/alert/alert.component';
import { ErrorComponent } from './pages/error/error.component';
import { LoginComponent } from './pages/login/login.component';
import { ShortenPipe } from './pipes/shorten/shorten.pipe';
import { RouterModule } from '@angular/router';
import { NgxSpinnerModule } from 'ngx-spinner';
import { SortingDirective } from './directives/sorting.directive';
import { BreadcrumbComponent } from './pages/breadcrumb/breadcrumb.component';

@NgModule({
  declarations: [
    ShortenPipe,
    AlertComponent,
    ErrorComponent,
    LoginComponent,
    SortingDirective,
    BreadcrumbComponent,
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    RouterModule,
    NgxSpinnerModule,
  ],
  exports: [SortingDirective, BreadcrumbComponent],
})
export class SharedModule {}
