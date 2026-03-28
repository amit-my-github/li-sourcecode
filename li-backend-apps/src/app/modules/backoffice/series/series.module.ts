import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SeriesRoutingModule } from './series-routing.module';
import { SeriesComponent } from './series.component';
import { SeriesOverviewComponent } from './series-overview/series-overview.component';
import { RouterModule } from '@angular/router';
import { CoreModule } from 'src/app/core/core.module';
import { SharedModule } from 'src/app/shared/shared.module';
import { JumpstartComponentsModule } from '@wk/components-angular15';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxSpinnerModule } from 'ngx-spinner';

@NgModule({
  declarations: [
    SeriesComponent,
    SeriesOverviewComponent
  ],
  imports: [
    CommonModule,
    SeriesRoutingModule,
    RouterModule,
    CoreModule,
    FormsModule,
    JumpstartComponentsModule,
    ReactiveFormsModule,
    SharedModule,
    NgxSpinnerModule,
  ]
})
export class SeriesModule { }
