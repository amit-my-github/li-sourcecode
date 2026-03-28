import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { HttpConfig } from './api-generic.type';
import { ApiOperations } from './api-operations';

@Injectable({
  providedIn: 'root',
})
export abstract class BaseapiService<T> implements ApiOperations<T> {
  protected readonly http: HttpClient;
  constructor(protected httpConfig: HttpConfig) {
    this.http = inject(HttpClient);
  }

  getJson<T>(params: any, subEndpoint?: string): Observable<T> {  
    let url = this.url;
    if (subEndpoint) {
      url += `/${subEndpoint}`;
    }
    return this.http.get<T>(url, { params: params });
  }
  
  get url(): string {
    const { baseUrl, endpoint } = this.httpConfig;
    return `${baseUrl}/${endpoint}`;
  }

  auth(params: any): Observable<T> {
    return this.http.post<T>(`${this.url}`, params, {}).pipe(
      map((data) => {
        return data;
      })
    );
  }

  save<T>(t: T): Observable<T> {
    return this.http.post<T>(this.url, t, {});
  }

  update<T>(id: number, t: T): Observable<T> {
    return this.http.put<T>(`${this.url}/${id}`, t, {});
  }

  findOne<T>(id: number): Observable<T> {
    return this.http.get<T>(`${this.url}/${id}`);
  }

  findAll<T>(): Observable<T[]> {
    return this.http.get<T[]>(`${this.url}`);
  }

  findByParameter<T>(params: any): Observable<T[]> {
    return this.http.get<T[]>(`${this.url}`, { params: params });
  }

  delete<T>(id: number): Observable<T> {
    return this.http.delete<T>(`${this.url}/${id}`);
  }

  getById<T>(id: any): Observable<T> {
    return this.http.get<T>(`${this.url}/${id}`);
  }
}
