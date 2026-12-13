import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

/**
 * State of a ticket. Corresponds to: TicketStatus.cs
 */
export enum TicketStatus {
  Valid = 1,
  Used = 2,
  Cancelled = 3
}

/**
 * A ticket. Corresponds to: TicketDto.cs
 */
export interface TicketDto {
  id: number;
  orderId: number;
  orderReference: string;
  /** random code; the QR code contains only this value */
  code: string;
  status: TicketStatus;
  /** ISO moment (UTC): when the ticket was scanned at the entrance */
  usedAtUtc: string | null;
  eventId: number;
  eventTitle: string;
  /** ISO moment (UTC) */
  eventStartsAtUtc: string;
  sectorName: string;
  rowLabel: string;
  number: number;
}

/**
 * Query parameters for GET /Tickets/mine
 * Corresponds to: ListMyTicketsQuery.cs
 */
export class ListMyTicketsRequest extends BasePagedQuery {
  /** search by event title */
  search?: string | null;
  /** only tickets with this status, null = all */
  status?: TicketStatus | null;
}

export type ListMyTicketsResponse = PageResult<TicketDto>;