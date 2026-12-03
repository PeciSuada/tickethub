import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  GetEventLookupsQueryDto,
  GetMyEventByIdQueryDto,
  ListAllEventsRequest,
  ListEventsResponse,
  ListMyEventsRequest,
  UpsertEventCommand,
  UploadEventImageResponse
} from './events-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';

@Injectable({
  providedIn: 'root'
})
export class EventsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Events`;
  private http = inject(HttpClient);

  /** GET /Events/lookups (Organizer): enabled categories and venues for the form. */
  lookups(): Observable<GetEventLookupsQueryDto> {
    return this.http.get<GetEventLookupsQueryDto>(`${this.baseUrl}/lookups`);
  }

  /** GET /Events/mine (Organizer): own events (paging, search, status, category). */
  listMine(request?: ListMyEventsRequest): Observable<ListEventsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListEventsResponse>(`${this.baseUrl}/mine`, { params });
  }

  /** GET /Events/all (Admin): all events of all organizers. */
  listAll(request?: ListAllEventsRequest): Observable<ListEventsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListEventsResponse>(`${this.baseUrl}/all`, { params });
  }

  /** GET /Events/{id} (Organizer): an own event (404 for somebody else's). */
  getById(id: number): Observable<GetMyEventByIdQueryDto> {
    return this.http.get<GetMyEventByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /Events (Organizer) -> { id } */
  create(payload: UpsertEventCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /Events/{id} (Organizer) */
  update(id: number, payload: UpsertEventCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /Events/{id} (Organizer, only a draft) */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /Events/{id}/image (Organizer), multipart/form-data, field "file".
   * The browser sets Content-Type (with the boundary) itself for a FormData body.
   */
  uploadImage(id: number, file: File): Observable<UploadEventImageResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<UploadEventImageResponse>(`${this.baseUrl}/${id}/image`, formData);
  }

  /** DELETE /Events/{id}/image (Organizer) */
  deleteImage(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}/image`);
  }
}