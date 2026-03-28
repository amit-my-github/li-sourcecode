import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CoreModule } from 'src/app/core/core.module';
import { SharedModule } from 'src/app/shared/shared.module';
import { JumpstartComponentsModule } from '@wk/components-angular15';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxSpinnerModule } from 'ngx-spinner';
import { FacetsOverviewComponent } from './facets-overview/facets-overview.component';
import { FacetsComponent } from './facets.component';
import { FacetsRoutingModule } from './facets-routing.module';

@NgModule({
  declarations: [
    FacetsComponent,
    FacetsOverviewComponent
  ],
  imports: [
    CommonModule,
    FacetsRoutingModule,
    RouterModule,
    CoreModule,
    FormsModule,
    JumpstartComponentsModule,
    ReactiveFormsModule,
    SharedModule,
    NgxSpinnerModule,
  ]
})
export class FacetsModule { }
