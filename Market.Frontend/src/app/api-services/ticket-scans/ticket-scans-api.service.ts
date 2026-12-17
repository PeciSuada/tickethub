import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ScanEventDto, ValidateTicketCommand, ValidateTicketResultDto } from './ticket-scans-api.model';

/** Entrance control (only the Scanner role; the backend answers 403 to everybody else). */
@Injectable({
  providedIn: 'root'
})
export class TicketScansApiService {
  private readonly baseUrl = `${environment.apiUrl}/TicketScans`;
  private http = inject(HttpClient);

  /** GET /TicketScans/events: the events the scanner can choose from. */
  events(): Observable<ScanEventDto[]> {
    return this.http.get<ScanEventDto[]>(`${this.baseUrl}/events`);
  }

  /** POST /TicketScans/validate: 200 with an outcome (a rejected ticket is not an error). */
  validate(command: ValidateTicketCommand): Observable<ValidateTicketResultDto> {
    return this.http.post<ValidateTicketResultDto>(`${this.baseUrl}/validate`, command);
  }
}