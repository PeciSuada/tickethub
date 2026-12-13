import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateReservationCommand, ReservationDetailsDto, ReservationQuoteDto } from './reservations-api.model';

/** Reservations of the logged-in buyer (every endpoint needs a login). */
@Injectable({
  providedIn: 'root'
})
export class ReservationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Reservations`;
  private http = inject(HttpClient);

  /** POST /Reservations: holds the chosen seats (409 when a seat is taken or a rule is broken). */
  create(command: CreateReservationCommand): Observable<ReservationDetailsDto> {
    return this.http.post<ReservationDetailsDto>(this.baseUrl, command);
  }

  /** GET /Reservations/active?eventId=: the own active reservation of the event, null (204) when there is none. */
  active(eventId: number): Observable<ReservationDetailsDto | null> {
    return this.http.get<ReservationDetailsDto | null>(`${this.baseUrl}/active`, { params: { eventId } });
  }

  /** GET /Reservations/{id}/quote: the total of the own active reservation in another currency (exchange rate from the server). */
  quote(id: number, currency: string): Observable<ReservationQuoteDto> {
    return this.http.get<ReservationQuoteDto>(`${this.baseUrl}/${id}/quote`, { params: { currency } });
  }

  /** GET /Reservations/mine: all own active reservations (an empty list may come as 204, then null). */
  mine(): Observable<ReservationDetailsDto[]> {
    return this.http.get<ReservationDetailsDto[] | null>(`${this.baseUrl}/mine`).pipe(map((list) => list ?? []));
  }

  /** DELETE /Reservations/{id}: gives up the own active reservation (204). */
  cancel(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}