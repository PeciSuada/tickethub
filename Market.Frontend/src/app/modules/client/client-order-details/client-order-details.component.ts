import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { GetOrderByIdQueryDto } from '../../../api-services/orders/orders-api.models';
import { OrderStatusHelper } from '../../../api-services/orders/order-status.helper';
import { TicketsApiService } from '../../../api-services/tickets/tickets-api.service';
import { TicketDto } from '../../../api-services/tickets/tickets-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { CurrencyService } from '../../../core/services/currency/currency.service';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * Detalji narudžbe kupca (/client/orders/:id). Backend vraća 404 za tuđu narudžbu.
 */
@Component({
  selector: 'app-client-order-details',
  standalone: false,
  templateUrl: './client-order-details.component.html',
  styleUrl: './client-order-details.component.scss'
})
export class ClientOrderDetailsComponent extends BaseComponent implements OnInit {
  private ordersApi = inject(OrdersApiService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);
  private ticketsApi = inject(TicketsApiService);
  protected currency = inject(CurrencyService);

  protected readonly statusHelper = OrderStatusHelper;

  order: GetOrderByIdQueryDto | null = null;
  /** tickets of a ticket order (empty for the old product orders) */
  tickets: TicketDto[] = [];

  ngOnInit(): void {
    // paramMap (a ne snapshot): ista komponenta se ponovo koristi ako se promijeni samo :id
    this.route.paramMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      this.loadOrder(Number(params.get('id')));
    });
  }

  loadOrder(id: number): void {
    this.startLoading();
    this.order = null;
    this.tickets = [];

    this.ordersApi
      .getById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (order) => {
          this.order = order;
          this.loadTickets(order);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  /** The QR codes: only ticket orders (with seats) have tickets. */
  private loadTickets(order: GetOrderByIdQueryDto): void {
    if (order.seats.length === 0) {
      return;
    }

    this.ticketsApi
      .byOrder(order.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (tickets) => (this.tickets = tickets),
        error: () => (this.tickets = [])
      });
  }

  retry(): void {
    this.loadOrder(Number(this.route.snapshot.paramMap.get('id')));
  }
}
