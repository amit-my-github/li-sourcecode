import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SeriesComponent } from './series.component';
import { SeriesOverviewComponent } from './series-overview/series-overview.component';
import { AppConstants } from 'src/app/constants/app.constants';

const routes: Routes = [
  { 
    path: '', 
    component: SeriesComponent, 
    children: [
      {
        path: '',
        component: SeriesOverviewComponent  ,
        data: { breadcrumb: AppConstants.SERIES },
      },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class SeriesRoutingModule { }
