/**
 * Answer of the entrance control. Corresponds to: TicketScanOutcome.cs
 */
export enum TicketScanOutcome {
  Accepted = 1,
  Unknown = 2,
  AlreadyUsed = 3,
  Cancelled = 4,
  WrongEvent = 5
}

/** An event that can be controlled. Corresponds to: ScanEventDto.cs */
export interface ScanEventDto {
  id: number;
  title: string;
  /** ISO moment (UTC) */
  startsAtUtc: string;
  venueName: string;
}

/** Body of POST /TicketScans/validate. Corresponds to: ValidateTicketCommand.cs */
export interface ValidateTicketCommand {
  /** the code from the QR code */
  code: string;
  /** the event that is controlled */
  eventId: number;
}

/** Corresponds to: ValidateTicketResultDto.cs */
export interface ValidateTicketResultDto {
  outcome: TicketScanOutcome;
  message: string;
  eventTitle: string | null;
  sectorName: string | null;
  rowLabel: string | null;
  number: number | null;
  /** ISO moment (UTC): when the ticket was scanned */
  usedAtUtc: string | null;
}