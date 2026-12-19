import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { GetOrderByIdQueryDto, OrderStatusType } from '../../../api-services/orders/orders-api.models';
import { OrderStatusHelper } from '../../../api-services/orders/order-status.helper';
import { TicketsApiService } from '../../../api-services/tickets/tickets-api.service';
import { TicketDto, TicketStatus } from '../../../api-services/tickets/tickets-api.model';
import { CheckoutApiService } from '../../../api-services/checkout/checkout-api.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { TranslateService } from '@ngx-translate/core';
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
  private checkoutApi = inject(CheckoutApiService);
  private dialogHelper = inject(DialogHelperService);
  private toasterService = inject(ToasterService);
  private translateService = inject(TranslateService);

  /** true while the cancel request is running (the button is disabled) */
  isCancelling = false;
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

  /** The button is shown for a PAID ticket order whose tickets are not used. The server checks the deadline. */
  canCancel(): boolean {
    return (
      !!this.order &&
      this.order.seats.length > 0 &&
      this.order.status === OrderStatusType.Paid &&
      !this.tickets.some((t) => t.status === TicketStatus.Used)
    );
  }

  /** Asks for a confirmation and then cancels the order and refunds the payment. */
  cancelOrder(): void {
    const order = this.order;
    if (!order || this.isCancelling) {
      return;
    }

    const amount = `${(order.currencyAmount ?? order.totalAmount).toFixed(2).replace('.', ',')} ${order.currency ?? 'KM'}`;

    this.dialogHelper
      .confirm('REFUND.CONFIRM_TITLE', 'REFUND.CONFIRM_TEXT', { amount }, 'undo')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => {
        if (result?.button === DialogButton.YES) {
          this.doCancel(order.id);
        }
      });
  }

  private doCancel(orderId: number): void {
    this.isCancelling = true;

    this.checkoutApi
      .cancelOrder(orderId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isCancelling = false;
          this.toasterService.success(this.translateService.instant('REFUND.DONE'));
          this.loadOrder(orderId);
        },
        error: (err) => {
          this.isCancelling = false;
          this.toasterService.error(getErrorMessage(err));
        }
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
