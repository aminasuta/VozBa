import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { ListStationsRequest, ListStationsResponse } from './stations-api.model';

@Injectable({
  providedIn: 'root',
})
export class StationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Stations`;
  private http = inject(HttpClient);


  list(request?: ListStationsRequest): Observable<ListStationsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListStationsResponse>(this.baseUrl, { params });
  }
}
