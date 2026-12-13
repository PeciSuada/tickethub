import { Component, Input, OnChanges } from '@angular/core';
import { toDataURL } from 'qrcode';
import { TicketDto, TicketStatus } from '../../../api-services/tickets/tickets-api.model';

/**
 * One ticket: event, seat, status and the QR code. The QR code is drawn in the browser and contains ONLY the ticket code.
 */
@Component({
  selector: 'app-ticket-card',
  standalone: false,
  templateUrl: './ticket-card.component.html',
  styleUrl: './ticket-card.component.scss'
})
export class TicketCardComponent implements OnChanges {
  @Input({ required: true }) ticket!: TicketDto;

  /** false on the order details page (the link would point to the same page) */
  @Input() showOrderLink = true;

  protected readonly TicketStatus = TicketStatus;

  /** the QR code as an image (data URL), empty until it is drawn */
  qrDataUrl = '';

  ngOnChanges(): void {
    toDataURL(this.ticket.code, { width: 220, margin: 1 })
      .then((url) => (this.qrDataUrl = url))
      .catch(() => (this.qrDataUrl = ''));
  }
}