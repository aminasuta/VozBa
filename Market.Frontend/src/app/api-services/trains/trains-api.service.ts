import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  GetTrainByIdQueryDto,
  ListTrainsRequest,
  ListTrainsResponse,
  UpsertTrainCommand
} from './trains-api.model';

@Injectable({
  providedIn: 'root',
})
export class TrainsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Trains`;
  private http = inject(HttpClient);

  /** GET /Trains – paged list with search */
  list(request?: ListTrainsRequest): Observable<ListTrainsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListTrainsResponse>(this.baseUrl, { params });
  }

  /** GET /Trains/{id} */
  getById(id: number): Observable<GetTrainByIdQueryDto> {
    return this.http.get<GetTrainByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /Trains → { id } */
  create(payload: UpsertTrainCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /Trains/{id} → 204 */
  update(id: number, payload: UpsertTrainCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /Trains/{id} → 204 */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
