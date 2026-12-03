import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { EventPriceItemDto, SetEventPriceCommand } from './event-prices-api.model';

@Injectable({
  providedIn: 'root'
})
export class EventPricesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Events`;
  private http = inject(HttpClient);

  /** GET /Events/{eventId}/prices (Organizer, own event): seat categories of the venue with the price or null. */
  list(eventId: number): Observable<EventPriceItemDto[]> {
    return this.http.get<EventPriceItemDto[]>(`${this.baseUrl}/${eventId}/prices`);
  }

  /** PUT /Events/{eventId}/prices/{seatCategoryId}: creates the price or changes the existing one. */
  set(eventId: number, seatCategoryId: number, payload: SetEventPriceCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${eventId}/prices/${seatCategoryId}`, payload);
  }

  /** DELETE /Events/{eventId}/prices/{seatCategoryId} */
  remove(eventId: number, seatCategoryId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${eventId}/prices/${seatCategoryId}`);
  }
}