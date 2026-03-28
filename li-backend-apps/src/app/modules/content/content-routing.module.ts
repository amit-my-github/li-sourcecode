import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ManagerComponent } from './manager/manager.component';
import { ContentComponent } from './content.component';
import { WorklistComponent } from './worklist/worklist.component';

const routes: Routes = [
  { path: '', redirectTo: 'worklist', pathMatch: 'full' },
  {
    path: '',
    component: ContentComponent,
    children: [
      { path: 'worklist', component: WorklistComponent },
      { path: 'manager', component: ManagerComponent }
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class ContentRoutingModule {}