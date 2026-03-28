import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { BackofficeComponent } from './backoffice.component';
import { AppConstants } from 'src/app/constants/app.constants';

const routes: Routes = [
  { path: '', redirectTo: 'publishers', pathMatch: 'full' },
  {
    path: '',
    component: BackofficeComponent,
    children: [
      {
        path: 'accesscodes',
        data: { breadcrumb: AppConstants.ACCESSCODES },
        children: [
          { path: '',  loadChildren: () => import('./accesscode/accesscode.module').then(m => m.AccesscodeModule) },
        ],
      },
      {
        path: 'publishers',
        data: { breadcrumb: AppConstants.PUBLISHERS },
        children: [
          { path: '', loadChildren: () => import('./publishers/publishers.module').then(m => m.PublishersModule) },
        ],
      },
      {
        path: 'publicationtitles',
        data: { breadcrumb: AppConstants.PUBLICATION_TITLES },
        children: [
          { path: '', loadChildren: () => import('./publication/publication.module').then(m => m.PublicationModule) },
        ],
      },
      {
        path: 'series',
        data: { breadcrumb: AppConstants.SERIES },
        children: [
          { path: '', loadChildren: () => import('./series/series.module').then(m => m.SeriesModule) }          
        ],
      },
      {
        path: 'facets',
        data: { breadcrumb: AppConstants.FACETS },
        children: [
          { path: '', loadChildren: () => import('./facets/facets.module').then(m => m.FacetsModule) }          
        ],
      },
    ],
  }, 
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class BackofficeRoutingModule { }
