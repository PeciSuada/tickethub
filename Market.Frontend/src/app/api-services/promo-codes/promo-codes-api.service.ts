import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CheckPromoCodeDto,
  ListPromoCodesRequest,
  ListPromoCodesResponse,
  PromoCodeDto,
  PromoCodeEventLookupDto,
  UpsertPromoCodeCommand
} from './promo-codes-api.model';

/**
 * Promo codes. Management (list, create, update, delete) needs the Admin or the Organizer role;
 * check() can be used by any logged-in buyer.
 */
@Injectable({
  providedIn: 'root'
})
export class PromoCodesApiService {
  private readonly baseUrl = `${environment.apiUrl}/PromoCodes`;
  private http = inject(HttpClient);

  /** GET /PromoCodes */
  list(request?: ListPromoCodesRequest): Observable<ListPromoCodesResponse> {
    const params = request ? buildHttpParams(request) : undefined;
    return this.http.get<ListPromoCodesResponse>(this.baseUrl, { params });
  }

  /** GET /PromoCodes/{id} */
  getById(id: number): Observable<PromoCodeDto> {
    return this.http.get<PromoCodeDto>(`${this.baseUrl}/${id}`);
  }

  /** GET /PromoCodes/events */
  events(): Observable<PromoCodeEventLookupDto[]> {
    return this.http.get<PromoCodeEventLookupDto[]>(`${this.baseUrl}/events`);
  }

  /** GET /PromoCodes/check?code=&eventId= -> 404 no such code, 409 the code cannot be used (reason in the message) */
  check(code: string, eventId: number): Observable<CheckPromoCodeDto> {
    const params = new HttpParams().set('code', code).set('eventId', eventId);
    return this.http.get<CheckPromoCodeDto>(`${this.baseUrl}/check`, { params });
  }

  /** POST /PromoCodes -> 201 { id } */
  create(payload: UpsertPromoCodeCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /** PUT /PromoCodes/{id} -> 204 */
  update(id: number, payload: UpsertPromoCodeCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /PromoCodes/{id} -> 204 */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}