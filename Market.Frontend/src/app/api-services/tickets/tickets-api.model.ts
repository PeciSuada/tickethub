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