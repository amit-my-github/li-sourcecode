import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AccesscodeComponent } from './accesscode.component';
import { AccessCodeListComponent } from './access-code-overview/access-code-overview.component';
import { AddAccessCodeComponent } from './add-access-code/add-access-code/add-access-code.component';
import { AppConstants } from 'src/app/constants/app.constants';
import { AccessCodeDetailComponent } from './access-code-detail/access-code-detail.component';

const routes: Routes = [
  { 
    path: '',
    component: AccesscodeComponent,
    children: [
      {
        path: '',
        component: AccessCodeListComponent,
        data: { breadcrumb: AppConstants.ACCESSCODES },
      },
      {
        path: 'new',
        component: AddAccessCodeComponent,
        data: { breadcrumb: AppConstants.CREATE_ACCESS_CODE },
      },
      {
        path: ':id',
        component: AddAccessCodeComponent,
        data: { breadcrumb: AppConstants.EDIT_ACCESS_CODE },
      },
      {
        path: ':accessCode/publicationtitles',
        component: AccessCodeDetailComponent,
        data: { breadcrumb: { label: AppConstants.ACCESSCODE_DETAIL, skip: true } },
      },
    ]
 },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AccesscodeRoutingModule { }
