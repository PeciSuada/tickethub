import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CheckoutPreviewDto, PayReservationCommand, PaymentResultDto } from './checkout-api.model';
import { RefundResultDto } from './refund-api.model';

/** Payment of a reservation of the logged-in buyer. */
@Injectable({
  providedIn: 'root'
})
export class CheckoutApiService {
  private readonly baseUrl = `${environment.apiUrl}/TicketOrders`;
  private http = inject(HttpClient);

  /** GET /TicketOrders/preview: the price breakdown (promo code, currency, exchange rate are calculated by the server). */
  preview(reservationId: number, currency: string | null, promoCode: string | null): Observable<CheckoutPreviewDto> {
    let params = new HttpParams().set('reservationId', reservationId);
    if (currency) {
      params = params.set('currency', currency);
    }
    if (promoCode) {
      params = params.set('promoCode', promoCode);
    }
    return this.http.get<CheckoutPreviewDto>(`${this.baseUrl}/preview`, { params });
  }

  /** POST /TicketOrders/{orderId}/cancel: cancels an own paid order and refunds it (409: deadline passed, ticket used). */
  cancelOrder(orderId: number): Observable<RefundResultDto> {
    return this.http.post<RefundResultDto>(`${this.baseUrl}/${orderId}/cancel`, {});
  }

  /** POST /TicketOrders/pay: 409 when the reservation expired or a seat was sold, 400/409 when the card is declined. */
  pay(command: PayReservationCommand): Observable<PaymentResultDto> {
    return this.http.post<PaymentResultDto>(`${this.baseUrl}/pay`, command);
  }
}