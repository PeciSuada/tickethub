import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

/** Same numbers as EventStatus.cs on the backend. */
export enum EventStatus {
  Draft = 0,
  Published = 1,
  Cancelled = 2
}

/** Options for the status dropdowns (value + translation key). */
export const EVENT_STATUS_OPTIONS: { value: EventStatus; key: string }[] = [
  { value: EventStatus.Draft, key: 'EVENTS.STATUS.DRAFT' },
  { value: EventStatus.Published, key: 'EVENTS.STATUS.PUBLISHED' },
  { value: EventStatus.Cancelled, key: 'EVENTS.STATUS.CANCELLED' }
];

/** Translation key of a status number, e.g. 1 -> EVENTS.STATUS.PUBLISHED. */
export function eventStatusKey(status: number): string {
  return EVENT_STATUS_OPTIONS.find((o) => o.value === status)?.key ?? 'EVENTS.STATUS.DRAFT';
}

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Events/mine (organizer, own events only)
 * Corresponds to: ListMyEventsQuery.cs
 */
export class ListMyEventsRequest extends BasePagedQuery {
  /** title or venue name contains this text */
  search?: string | null;
  status?: EventStatus | null;
  eventCategoryId?: number | null;
}

/**
 * Query parameters for GET /Events/all (admin, all events)
 * Corresponds to: ListAllEventsQuery.cs
 */
export class ListAllEventsRequest extends BasePagedQuery {
  search?: string | null;
  status?: EventStatus | null;
  eventCategoryId?: number | null;
}

/**
 * Response item for GET /Events/mine and GET /Events/all
 * Corresponds to: EventListItemDto.cs
 */
export interface EventListItemDto {
  id: number;
  title: string;
  startsAtUtc: string;
  endsAtUtc: string;
  status: number;
  eventCategoryId: number;
  eventCategoryName: string;
  venueId: number;
  venueName: string;
  cityName: string;
  organizerName: string;
  imageUrl: string | null;
}

export type ListEventsResponse = PageResult<EventListItemDto>;

/**
 * Response for GET /Events/{id}
 * Corresponds to: GetMyEventByIdQueryDto.cs
 */
export interface GetMyEventByIdQueryDto {
  id: number;
  title: string;
  description: string | null;
  startsAtUtc: string;
  endsAtUtc: string;
  eventCategoryId: number;
  venueId: number;
  status: number;
  imageUrl: string | null;
}

/**
 * Response for GET /Events/lookups
 * Corresponds to: GetEventLookupsQueryDto.cs
 */
export interface EventLookupItemDto {
  id: number;
  name: string;
}

export interface EventVenueLookupItemDto {
  id: number;
  name: string;
  cityName: string;
}

export interface GetEventLookupsQueryDto {
  categories: EventLookupItemDto[];
  venues: EventVenueLookupItemDto[];
}

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Events and PUT /Events/{id}
 * Corresponds to: CreateEventCommand.cs and UpdateEventCommand.cs
 */
export interface UpsertEventCommand {
  title: string;
  description: string | null;
  startsAtUtc: string;
  endsAtUtc: string;
  eventCategoryId: number;
  venueId: number;
  status: EventStatus;
}

/** Response for POST /Events/{id}/image */
export interface UploadEventImageResponse {
  imageUrl: string;
}