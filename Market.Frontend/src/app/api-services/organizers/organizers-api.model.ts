import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Organizers (admin)
 * Corresponds to: ListOrganizersQuery.cs
 */
export class ListOrganizersRequest extends BasePagedQuery {
  /** display name or user e-mail contains this text */
  search?: string | null;
}

/**
 * Response item for GET /Organizers
 * Corresponds to: ListOrganizersQueryDto.cs
 */
export interface ListOrganizersQueryDto {
  id: number;
  userId: number;
  displayName: string;
  userFullName: string;
  userEmail: string;
  contactEmail: string | null;
  phoneNumber: string | null;
  websiteUrl: string | null;
}

/**
 * Paged response for GET /Organizers
 */
export type ListOrganizersResponse = PageResult<ListOrganizersQueryDto>;

/**
 * Response for GET /Organizers/me
 * Corresponds to: GetMyOrganizerProfileQueryDto.cs
 */
export interface GetMyOrganizerProfileQueryDto {
  id: number;
  displayName: string;
  description: string | null;
  contactEmail: string | null;
  phoneNumber: string | null;
  websiteUrl: string | null;
  userEmail: string;
}

// === COMMANDS (WRITE) ===

/**
 * Command for PUT /Organizers/me (own profile only, no id)
 * Corresponds to: UpdateMyOrganizerProfileCommand.cs
 */
export interface UpdateMyOrganizerProfileCommand {
  displayName: string;
  description: string | null;
  contactEmail: string | null;
  phoneNumber: string | null;
  websiteUrl: string | null;
}