import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PublicationRoutingModule } from './publication-routing.module';
import { PublicationComponent } from './publication.component';
import { JumpstartComponentsModule } from '@wk/components-angular15';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CoreModule } from 'src/app/core/core.module';
import { PublicationOverviewComponent } from './publication-overview/publication-overview.component';
import { AddPublicationTitleComponent } from './add-publication-title/add-publication-title.component';
import { PublicationTitleDetailComponent } from './publication-title-detail/publication-title-detail.component';
import { SharedModule } from 'src/app/shared/shared.module';
import { NgxSpinnerModule } from 'ngx-spinner';

@NgModule({
  declarations: [
    PublicationComponent,
    PublicationOverviewComponent,
    AddPublicationTitleComponent,
    PublicationTitleDetailComponent,
  ],
  imports: [
    CommonModule,
    PublicationRoutingModule,
    JumpstartComponentsModule,
    CoreModule,
    ReactiveFormsModule,
    FormsModule,
    SharedModule,
    NgxSpinnerModule,
  ],
  exports:[PublicationOverviewComponent]
})
export class PublicationModule { }
