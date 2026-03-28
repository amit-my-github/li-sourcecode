import { HttpHeaders, HttpParams } from '@angular/common/http';

export interface HttpConfig {
  baseUrl: string;
  endpoint: string;
}

export type HttpRequestOptions = {
  headers?: _httpHeaders;
  params?: _httpParams;
  observe?: _observe;
  reportProgress?: boolean;
  responseType?: _responseType;
  withCredentials?: boolean;
};

export type HttpOptions<T = any> = HttpRequestOptions & {
  urlRewrite?: string;
  urlPostfix?: string;
  mapFn?: (res: any) => T;
};
export type HttpMethod = {
  Get: 'GET';
  Post: 'POST';
  Put: 'PUT';
  Patch: 'PATCH';
  Delete: 'DELETE';
};
export type HttpMethods = 'GET' | 'POST' | 'PUT' | 'PATCH' | 'DELETE';
type _observe = 'body' | 'events' | 'response';
type _responseType = 'arraybuffer' | 'blob' | 'document' | 'json' | 'text';
type _httpParams = HttpParams | { [params: string]: string | string[] };
type _httpHeaders = HttpHeaders | { [headers: string]: string | string[] };
export type HttpGetListOptions<T = any> = HttpOptions<T>;
export type HttpGetSingleOptions<T = any> = HttpOptions<T>;
export type HttpAddOptions<T = any> = HttpOptions<T> & {
  method?: 'POST';
};
export type HttpUpdateOptions<T = any> = HttpOptions<T> & {
  method?: 'PUT' | 'PATCH';
};
export type HttpDeleteOptions<T = any> = HttpOptions<T>;
