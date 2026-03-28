import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { BaseapiService } from '../../base';
import { IPublisherResponse } from 'src/app/shared/models/publisher/publisher.response.interface';
import { Publisher } from 'src/app/shared/models/publisher/publisher.model';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root',
})
export class PublisherService extends BaseapiService<IPublisherResponse> {
  constructor() {
    super({ baseUrl: environment.apiBaseUrl, endpoint: 'publishers' });
  }

  getPublisherId(id: number): Observable<Publisher> {
    return this.getById<Publisher>(id);
  }

  deletePublisher(id: number): Observable<void> {
    return this.delete(id);
  }

  createPublisher(publisher: Publisher): Observable<Publisher> {
    return this.save(publisher);
  }

  updatePublisher(publisher: Publisher): Observable<Publisher> {
    return this.update(publisher.id, publisher);
  }

  getAllPublishers(params: any): Observable<IPublisherResponse> {
    return this.getJson<IPublisherResponse>(params);
  }
}
