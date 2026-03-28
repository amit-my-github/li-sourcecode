import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { BaseapiService } from '../../base';
import { AccessCodeList, AccessCode } from 'src/app/shared/models/accesscode/accesscode.model';
import { IPublicationResponse } from 'src/app/shared/models/publications/publicationtitle.response.interface';

@Injectable({
  providedIn: 'root',
})
export class AccessCodeService extends BaseapiService<AccessCodeList> {
  constructor() {
    super({ baseUrl: environment.apiBaseUrl, endpoint: 'access-codes' });
  }

  createAccessCode(accessCode: AccessCode): Observable<AccessCode> {
    return this.save(accessCode);
  }

  updateAccessCode(accessCode: AccessCode): Observable<AccessCode> {
    return this.update(accessCode.id, accessCode);
  }

  getAccessCodeById(id: number): Observable<AccessCode> {
    return this.getById<AccessCode>(id);
  }

  deleteAccessCode(id: number): Observable<void> {
    return this.delete(id);
  }

  getAllAccessCodes(params: any): Observable<AccessCodeList> {
    return this.getJson<AccessCodeList>(params);
  }

  getPublicationTitles(subEndpoint: string, queryParams: any): Observable<IPublicationResponse> {
    return this.getJson<IPublicationResponse>(queryParams, subEndpoint);
  }

}
