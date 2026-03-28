import { Observable } from 'rxjs';

export interface ApiOperations<T> {
  getById<T>(id: number): Observable<T>;
  save<T>(t: T): Observable<T>;
  update<T>(id: number, t: T): Observable<T>;
  findOne<T>(id: number): Observable<T>;
  findAll<T>(): Observable<T[]>;
  findByParameter<T>(params: any): Observable<T[] | T>;
  delete<T>(id: number): Observable<T>;
  getJson<T>(params: any): Observable<T>;
}
