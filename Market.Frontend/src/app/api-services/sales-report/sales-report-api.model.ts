import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

/** One row of the report (money in KM). Corresponds to: SalesReportRowDto */
export interface SalesReportRowDto {
  eventId: number;
  title: string;
  /** ISO moment (UTC) */
  startsAtUtc: string;
  organizerName: string;
  orders: number;
  ticketsSold: number;
  ticketsRefunded: number;
  grossBase: number;
  refundedBase: number;
  netBase: number;
}

/** Sums over the whole filter. Corresponds to: SalesReportTotalsDto */
export interface SalesReportTotalsDto {
  events: number;
  orders: number;
  ticketsSold: number;
  ticketsRefunded: number;
  grossBase: number;
  refundedBase: number;
  netBase: number;
}

/** The filter without paging (also used for the totals and the CSV export). */
export interface SalesReportFilter {
  /** day, format yyyy-MM-dd */
  from?: string | null;
  /** day, format yyyy-MM-dd (the day is included) */
  to?: string | null;
  /** search by event title */
  search?: string | null;
}

/** Query parameters for GET /SalesReport. Corresponds to: ListSalesReportQuery.cs */
export class ListSalesReportRequest extends BasePagedQuery implements SalesReportFilter {
  from?: string | null;
  to?: string | null;
  search?: string | null;
}

export type ListSalesReportResponse = PageResult<SalesReportRowDto>;