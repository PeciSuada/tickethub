import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { EventLookupItemDto } from './events-api.model';

/**
 * Query parameters for GET /Events (public, no login)
 * Corresponds to: ListPublicEventsQuery.cs
 */
export class ListPublicEventsRequest extends BasePagedQuery {
  /** title or venue name contains this text */
  search?: string | null;
  eventCategoryId?: number | null;
  cityId?: number | null;
  /** ISO moment: events that start at this moment or later */
  from?: string | null;
  /** ISO moment: events that start before this moment */
  to?: string | null;
}

/**
 * Response item for GET /Events
 * Corresponds to: PublicEventListItemDto.cs
 */
export interface PublicEventListItemDto {
  id: number;
  title: string;
  startsAtUtc: string;
  endsAtUtc: string;
  eventCategoryId: number;
  eventCategoryName: string;
  venueId: number;
  venueName: string;
  cityName: string;
  organizerName: string;
  imageUrl: string | null;
  /** the lowest ticket price in KM */
  minPrice: number | null;
}

export type ListPublicEventsResponse = PageResult<PublicEventListItemDto>;

/**
 * Response for GET /Events/filters
 * Corresponds to: GetPublicEventFiltersQueryDto.cs
 */
export interface GetPublicEventFiltersQueryDto {
  categories: EventLookupItemDto[];
  cities: EventLookupItemDto[];
}