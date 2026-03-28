import { Injectable } from '@angular/core';
import { BaseapiService } from '../../base';
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';
import { IFacetsResponse } from 'src/app/shared/models/facets/facets.model';

@Injectable({
  providedIn: 'root',
})
export class FacetsService extends BaseapiService<IFacetsResponse> {
  constructor() {
    super({ baseUrl: environment.apiBaseUrl, endpoint: 'facets-categories' });
  }

  getAllFacets(params: any): Observable<IFacetsResponse> {
    return this.getJson<IFacetsResponse>(params);
  }
}
