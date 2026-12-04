import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  GetPublicEventDetailsQueryDto,
  GetPublicEventFiltersQueryDto,
  ListPublicEventsRequest,
  ListPublicEventsResponse
} from './public-events-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

/** Public (anonymous) endpoints of the events. The organizer and admin endpoints are in EventsApiService. */
@Injectable({
  providedIn: 'root'
})
export class PublicEventsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Events`;
  private http = inject(HttpClient);

  /** GET /Events: published upcoming events (paging, search, category, city, date range). */
  list(request?: ListPublicEventsRequest): Observable<ListPublicEventsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListPublicEventsResponse>(this.baseUrl, { params });
  }

  /** GET /Events/{id}/details: one published event with the seat map, prices and taken seats. */
  details(id: number): Observable<GetPublicEventDetailsQueryDto> {
    return this.http.get<GetPublicEventDetailsQueryDto>(`${this.baseUrl}/${id}/details`);
  }

  /** GET /Events/filters: categories and cities for the filter dropdowns. */
  filters(): Observable<GetPublicEventFiltersQueryDto> {
    return this.http.get<GetPublicEventFiltersQueryDto>(`${this.baseUrl}/filters`);
  }
}