import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

/**
 * Query parameters for GET /PromoCodes (admin: all codes, organizer: only his own)
 * Corresponds to: ListPromoCodesQuery.cs
 */
export class ListPromoCodesRequest extends BasePagedQuery {
  /** search by code */
  search?: string | null;
  /** true = only active, false = only inactive, null = all */
  isActive?: boolean | null;
}

/**
 * Item of GET /PromoCodes and response of GET /PromoCodes/{id}
 * Corresponds to: PromoCodeDto.cs
 */
export interface PromoCodeDto {
  id: number;
  code: string;
  discountPercent: number;
  /** ISO string (UTC) or null = no limit */
  validFromUtc: string | null;
  /** ISO string (UTC): last valid DAY, or null = no limit */
  validToUtc: string | null;
  /** null = unlimited */
  maxUses: number | null;
  usedCount: number;
  isActive: boolean;
  eventId: number | null;
  eventTitle: string | null;
}

export type ListPromoCodesResponse = PageResult<PromoCodeDto>;

/**
 * Command for POST /PromoCodes and PUT /PromoCodes/{id}
 * Corresponds to: CreatePromoCodeCommand.cs / UpdatePromoCodeCommand.cs
 */
export interface UpsertPromoCodeCommand {
  code: string;
  discountPercent: number;
  validFromUtc?: string | null;
  validToUtc?: string | null;
  maxUses?: number | null;
  isActive: boolean;
  eventId?: number | null;
}

/**
 * Item of GET /PromoCodes/events (dropdown of the form)
 */
export interface PromoCodeEventLookupDto {
  id: number;
  title: string;
}

/**
 * Response of GET /PromoCodes/check
 */
export interface CheckPromoCodeDto {
  code: string;
  discountPercent: number;
}