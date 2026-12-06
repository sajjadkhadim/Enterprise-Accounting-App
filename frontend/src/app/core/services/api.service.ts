
import { Injectable, inject } from '@angular/core';
import {
  HttpClient,
  HttpParams
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  get<T>(
    endpoint: string,
    params?: Record<string, string | number | boolean>
  ): Observable<T> {
    let httpParams = new HttpParams();

    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        httpParams = httpParams.set(key, String(value));
      });
    }

    return this.http.get<T>(
      this.buildUrl(endpoint),
      { params: httpParams }
    );
  }

  post<TResponse, TRequest = unknown>(
    endpoint: string,
    body: TRequest
  ): Observable<TResponse> {
    return this.http.post<TResponse>(
      this.buildUrl(endpoint),
      body
    );
  }

  put<TResponse, TRequest = unknown>(
    endpoint: string,
    body: TRequest
  ): Observable<TResponse> {
    return this.http.put<TResponse>(
      this.buildUrl(endpoint),
      body
    );
  }

  delete<T>(endpoint: string): Observable<T> {
    return this.http.delete<T>(this.buildUrl(endpoint));
  }

  private buildUrl(endpoint: string): string {
    return `${this.baseUrl}/${endpoint.replace(/^\/+/, '')}`;
  }
}
