import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { ListMyTicketsRequest, ListMyTicketsResponse, TicketDto } from './tickets-api.model';

/** Tickets of the logged-in buyer. */
@Injectable({
  providedIn: 'root'
})
export class TicketsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Tickets`;
  private http = inject(HttpClient);

  /** GET /Tickets/mine: all own tickets (search by event, filter by status, paging). */
  mine(request?: ListMyTicketsRequest): Observable<ListMyTicketsResponse> {
    const params = request ? buildHttpParams(request) : undefined;
    return this.http.get<ListMyTicketsResponse>(`${this.baseUrl}/mine`, { params });
  }

  /** GET /Tickets/order/{orderId}: the tickets of an own order (404 for somebody else's order). */
  byOrder(orderId: number): Observable<TicketDto[]> {
    return this.http.get<TicketDto[]>(`${this.baseUrl}/order/${orderId}`);
  }
}