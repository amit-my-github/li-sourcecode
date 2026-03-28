import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PublicationComponent } from './publication.component';
import { AppConstants } from 'src/app/constants/app.constants';
import { PublicationOverviewComponent } from './publication-overview/publication-overview.component';
import { AddPublicationTitleComponent } from './add-publication-title/add-publication-title.component';

const routes: Routes = [
  { 
    path: '', 
    component: PublicationComponent, 
    children: [
      {
        path: '',
        component: PublicationOverviewComponent,
        data: { breadcrumb: AppConstants.PUBLICATION_TITLE },
      },
      {
        path: 'new',
        component: AddPublicationTitleComponent,
        data: { breadcrumb: AppConstants.CREATE_PUBLICATION_TITLE },
      },
      {
        path: ':id',
        component: AddPublicationTitleComponent,
        data: { breadcrumb: AppConstants.EDIT_PUBLICATION_TITLE },
      },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublicationRoutingModule { }
