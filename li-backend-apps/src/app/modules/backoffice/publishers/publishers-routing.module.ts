import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AddPublisherComponent } from './add-publisher/add-publisher.component';
import { AppConstants } from 'src/app/constants/app.constants';
import { PublisherOverviewComponent } from './publisher-overview/publisher-overview.component';
import { PublishersComponent } from './publishers.component';

const routes: Routes = [
  { 
    path: '', 
    component: PublishersComponent, 
    children: [
      {
        path: '',
        component: PublisherOverviewComponent  ,
        data: { breadcrumb: AppConstants.PUBLISHERS },
      },
      {
        path: 'new',
        component: AddPublisherComponent,
        data: { breadcrumb: AppConstants.CREATE_PUBLISHER },
      },
      {
        path: ':id',
        component: AddPublisherComponent,
        data: { breadcrumb: AppConstants.EDIT_PUBLISHER },
      },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublishersRoutingModule { }
