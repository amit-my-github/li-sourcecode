import { CommonModule } from '@angular/common';
import { FooterComponent } from './layout/footer/footer.component';
import { HeaderComponent } from './layout/header/header.component';
import { JumpstartComponentsModule } from '@wk/components-angular15';
import { NgModule } from '@angular/core';
import { interceptorProviders } from './interceptorProviders';
import { MainLayoutComponent } from './layout/main-layout.component';
import { RouterModule } from '@angular/router';

@NgModule({
  declarations: [FooterComponent, HeaderComponent, MainLayoutComponent],
  imports: [CommonModule, JumpstartComponentsModule, RouterModule],
  exports: [FooterComponent, HeaderComponent, MainLayoutComponent],
  providers: [interceptorProviders],
})
export class CoreModule {}
