import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  GetDepartureByIdQueryDto,
  ListDeparturesRequest,
  ListDeparturesResponse,
  UpsertDepartureCommand
} from './departures-api.model';

@Injectable({
  providedIn: 'root',
})
export class DeparturesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Departures`;
  private http = inject(HttpClient);

  list(request?: ListDeparturesRequest): Observable<ListDeparturesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListDeparturesResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetDepartureByIdQueryDto> {
    return this.http.get<GetDepartureByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: UpsertDepartureCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpsertDepartureCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
