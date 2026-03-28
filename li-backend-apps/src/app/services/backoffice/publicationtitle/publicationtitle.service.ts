import { Injectable } from '@angular/core';
import { BaseapiService } from '../../base';
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';
import { IPublicationResponse } from 'src/app/shared/models/publications/publicationtitle.response.interface';
import { PublicationTitle } from 'src/app/shared/models/publications/publicationTitle.model';
import { PublicationTitles } from 'src/app/shared/models/publications/publicationTitles.model';

@Injectable({
  providedIn: 'root'
})
export class PublicationTitleService extends BaseapiService<IPublicationResponse> {

  constructor() {
    super({ baseUrl: environment.apiBaseUrl, endpoint: 'publicationtitles' });
  }

  createPublicationTitle(publicationTitle: PublicationTitle): Observable<PublicationTitle> {
    return this.save(publicationTitle);
  }

  updatePublicationTitle(publicationTitle: PublicationTitle): Observable<PublicationTitle> {
    return this.update(publicationTitle.id, publicationTitle);
  }

  getPublicationById(id: number): Observable<PublicationTitles> {
    return this.getById<PublicationTitles>(id);
  }

  getAllPublication(params: any): Observable<IPublicationResponse> {
    return this.getJson<IPublicationResponse>(params);
  }

  addLawArea(publicationId: number, lawArea: string): Observable<any> {
    return this.save<any>({ lawArea });
  }

  deleteLawArea(publicationId: number, categoryId: number): Observable<any> {
    return this.delete<any>(categoryId);
  }
  
}
