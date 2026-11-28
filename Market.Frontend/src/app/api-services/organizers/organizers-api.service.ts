import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ListOrganizersRequest,
  ListOrganizersResponse,
  GetMyOrganizerProfileQueryDto,
  UpdateMyOrganizerProfileCommand
} from './organizers-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class OrganizersApiService {
  private readonly baseUrl = `${environment.apiUrl}/Organizers`;
  private http = inject(HttpClient);

  /**
   * GET /Organizers
   * List all organizers (admin only).
   */
  list(request?: ListOrganizersRequest): Observable<ListOrganizersResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListOrganizersResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Organizers/me
   * Own profile of the logged-in organizer.
   */
  getMine(): Observable<GetMyOrganizerProfileQueryDto> {
    return this.http.get<GetMyOrganizerProfileQueryDto>(`${this.baseUrl}/me`);
  }

  /**
   * PUT /Organizers/me
   * Update the own profile of the logged-in organizer.
   */
  updateMine(payload: UpdateMyOrganizerProfileCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }
}