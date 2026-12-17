import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  ListSalesReportRequest,
  ListSalesReportResponse,
  SalesReportFilter,
  SalesReportTotalsDto
} from './sales-report-api.model';

/** Sales report: the admin gets all events, the organizer only his own (the server decides by the token). */
@Injectable({
  providedIn: 'root'
})
export class SalesReportApiService {
  private readonly baseUrl = `${environment.apiUrl}/SalesReport`;
  private http = inject(HttpClient);

  /** GET /SalesReport: rows per event (paging). */
  list(request: ListSalesReportRequest): Observable<ListSalesReportResponse> {
    return this.http.get<ListSalesReportResponse>(this.baseUrl, { params: buildHttpParams(request) });
  }

  /** GET /SalesReport/totals: sums over the whole filter. */
  totals(filter: SalesReportFilter): Observable<SalesReportTotalsDto> {
    return this.http.get<SalesReportTotalsDto>(`${this.baseUrl}/totals`, { params: this.filterParams(filter) });
  }

  /** GET /SalesReport/export: the CSV file (all rows of the filter). */
  exportCsv(filter: SalesReportFilter): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/export`, { params: this.filterParams(filter), responseType: 'blob' });
  }

  private filterParams(filter: SalesReportFilter): HttpParams {
    let params = new HttpParams();
    if (filter.from) {
      params = params.set('from', filter.from);
    }
    if (filter.to) {
      params = params.set('to', filter.to);
    }
    if (filter.search) {
      params = params.set('search', filter.search);
    }
    return params;
  }
}