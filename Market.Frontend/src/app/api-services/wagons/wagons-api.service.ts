import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateWagonCommand,
  GetWagonByIdQueryDto,
  ListWagonsRequest,
  ListWagonsResponse,
  UpdateWagonCommand
} from './wagons-api.model';

@Injectable({
  providedIn: 'root',
})
export class WagonsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Wagons`;
  private http = inject(HttpClient);


  list(request: ListWagonsRequest): Observable<ListWagonsResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<ListWagonsResponse>(this.baseUrl, { params });
  }

  /** GET /Wagons/{id} */
  getById(id: number): Observable<GetWagonByIdQueryDto> {
    return this.http.get<GetWagonByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /Wagons → { id } */
  create(payload: CreateWagonCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /Wagons/{id} → 204 */
  update(id: number, payload: UpdateWagonCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /Wagons/{id} → 204 */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
