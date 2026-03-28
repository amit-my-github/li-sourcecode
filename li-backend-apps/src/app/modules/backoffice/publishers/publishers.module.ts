import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PublishersRoutingModule } from './publishers-routing.module';
import { RouterModule } from '@angular/router';
import { CoreModule } from 'src/app/core/core.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { JumpstartComponentsModule } from '@wk/components-angular15';
import { SharedModule } from 'src/app/shared/shared.module';
import { NgxSpinnerModule } from 'ngx-spinner';
import { AddPublisherComponent } from './add-publisher/add-publisher.component';
import { PublisherOverviewComponent } from './publisher-overview/publisher-overview.component';
import { PublishersComponent } from './publishers.component';

@NgModule({
  declarations: [
    PublishersComponent,
    AddPublisherComponent,
    PublisherOverviewComponent,
  ],
  imports: [
    CommonModule,
    PublishersRoutingModule,
    RouterModule,
    CoreModule,
    FormsModule,
    JumpstartComponentsModule,
    ReactiveFormsModule,
    SharedModule,
    NgxSpinnerModule,
  ]
})
export class PublishersModule { }
