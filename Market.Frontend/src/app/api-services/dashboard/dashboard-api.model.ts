/** Life cycle of an event. Corresponds to: EventStatus.cs */
export enum DashboardEventStatus {
  Draft = 0,
  Published = 1,
  Cancelled = 2
}

/** Corresponds to: DashboardTotalsDto (money in KM) */
export interface DashboardTotalsDto {
  eventCount: number;
  capacity: number;
  ticketsSold: number;
  ticketsUsed: number;
  occupancyPercent: number;
  revenueBase: number;
  refundedBase: number;
}

/** Corresponds to: DashboardEventDto (money in KM) */
export interface DashboardEventDto {
  eventId: number;
  title: string;
  /** ISO moment (UTC) */
  startsAtUtc: string;
  status: DashboardEventStatus;
  venueName: string;
  organizerName: string;
  /** enabled seats of the venue */
  capacity: number;
  ticketsSold: number;
  /** scanned at the entrance */
  ticketsUsed: number;
  occupancyPercent: number;
  revenueBase: number;
  refundedBase: number;
}

/** Corresponds to: DashboardDto.cs */
export interface DashboardDto {
  totals: DashboardTotalsDto;
  events: DashboardEventDto[];
}