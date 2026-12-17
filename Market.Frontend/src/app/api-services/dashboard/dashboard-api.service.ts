import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DashboardDto } from './dashboard-api.model';

/** Statistics: the admin gets all events, the organizer only his own (the server decides by the token). */
@Injectable({
  providedIn: 'root'
})
export class DashboardApiService {
  private readonly baseUrl = `${environment.apiUrl}/Dashboard`;
  private http = inject(HttpClient);

  /** GET /Dashboard */
  get(): Observable<DashboardDto> {
    return this.http.get<DashboardDto>(this.baseUrl);
  }
}