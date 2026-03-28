import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { FacetsComponent } from './facets.component';
import { AppConstants } from 'src/app/constants/app.constants';
import { FacetsOverviewComponent } from './facets-overview/facets-overview.component';

const routes: Routes = [
  { 
    path: '', 
    component: FacetsComponent, 
    children: [
      {
        path: '',
        component: FacetsOverviewComponent  ,
        data: { breadcrumb: AppConstants.SERIES },
      },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class FacetsRoutingModule { }
