import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { CoreModule } from 'src/app/core/core.module';
import { RouterModule } from '@angular/router';
import { ContentComponent } from './content.component';
import { SharedModule } from 'src/app/shared/shared.module';
import { ContentRoutingModule } from './content-routing.module';
import { ManagerComponent } from './manager/manager.component';
import { WorklistComponent } from './worklist/worklist.component';

@NgModule({
  declarations: [WorklistComponent, ManagerComponent, ContentComponent],
  imports: [CommonModule, CoreModule, SharedModule, ContentRoutingModule, RouterModule],
})
export class ContentModule {}
