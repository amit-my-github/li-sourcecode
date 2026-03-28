import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AccesscodeRoutingModule } from './accesscode-routing.module';
import { AccesscodeComponent } from './accesscode.component';
import { AccessCodeDetailComponent } from './access-code-detail/access-code-detail.component';
import { AddAccessCodeComponent } from './add-access-code/add-access-code/add-access-code.component';
import { AccessCodeListComponent } from './access-code-overview/access-code-overview.component';
import { RouterModule } from '@angular/router';
import { CoreModule } from 'src/app/core/core.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { JumpstartComponentsModule } from '@wk/components-angular15';
import { SharedModule } from 'src/app/shared/shared.module';
import { NgxSpinnerModule } from 'ngx-spinner';
import { PublicationModule } from '../publication/publication.module';

@NgModule({
  declarations: [
    AccesscodeComponent,
    AccessCodeListComponent,
    AddAccessCodeComponent,
    AccessCodeDetailComponent,
  ],
  imports: [
    CommonModule,
    AccesscodeRoutingModule,
    RouterModule,
    CoreModule,
    FormsModule,
    JumpstartComponentsModule,
    ReactiveFormsModule,
    SharedModule,
    NgxSpinnerModule,
    PublicationModule
  ]
})
export class AccesscodeModule { }
