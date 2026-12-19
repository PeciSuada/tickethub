import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import { SalesReportApiService } from '../../../api-services/sales-report/sales-report-api.service';
import {
  ListSalesReportRequest,
  SalesReportFilter,
  SalesReportRowDto,
  SalesReportTotalsDto
} from '../../../api-services/sales-report/sales-report-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { userErrorMessage } from '../../../core/forms/user-error-message';
import { TranslateService } from '@ngx-translate/core';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { ToasterService } from '../../../core/services/toaster.service';

/**
 * Sales report (/client/sales-report): rows per event for a period (payment date), with search, paging, the totals of the
 * whole filter and a CSV export. The admin sees all events, the organizer only his own (the backend decides by the token).
 */
@Component({
  selector: 'app-sales-report',
  standalone: false,
  templateUrl: './sales-report.component.html',
  styleUrl: './sales-report.component.scss'
})
export class SalesReportComponent
  extends BaseListPagedComponent<SalesReportRowDto, ListSalesReportRequest>
  implements OnInit
{
  private api = inject(SalesReportApiService);
  private i18n = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  private toaster = inject(ToasterService);

  protected readonly isAdmin = inject(CurrentUserService).isAdmin;

  readonly searchControl = new FormControl('', { nonNullable: true });
  /** day chosen in the datepicker, null = no limit (the API gets yyyy-MM-dd) */
  readonly fromControl = new FormControl<Date | null>(null);
  readonly toControl = new FormControl<Date | null>(null);

  totals: SalesReportTotalsDto | null = null;
  exporting = false;

  constructor() {
    super();
    this.request = new ListSalesReportRequest();
  }

  ngOnInit(): void {
    this.initList();
    this.loadTotals();

    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => this.filterChanged());

    this.fromControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.filterChanged());
    this.toControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.filterChanged());
  }

  clearFilters(): void {
    this.searchControl.setValue('', { emitEvent: false });
    this.fromControl.setValue(null, { emitEvent: false });
    this.toControl.setValue(null, { emitEvent: false });
    this.filterChanged();
  }

  exportCsv(): void {
    this.exporting = true;

    this.api
      .exportCsv(this.currentFilter())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (blob) => {
          const url = URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = 'sales-report.csv';
          link.click();
          URL.revokeObjectURL(url);
          this.exporting = false;
        },
        error: (err) => {
          this.toaster.error(getErrorMessage(err));
          this.exporting = false;
        }
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(userErrorMessage(err, this.i18n))
      });
  }

  private currentFilter(): SalesReportFilter {
    return {
      from: this.toDay(this.fromControl.value),
      to: this.toDay(this.toControl.value),
      search: this.searchControl.value.trim() || null
    };
  }

  /** The calendar day the user picked, as yyyy-MM-dd (local day, no time zone shift). */
  private toDay(value: Date | null): string | null {
    if (!value || Number.isNaN(value.getTime())) {
      return null;
    }
    const month = String(value.getMonth() + 1).padStart(2, '0');
    const day = String(value.getDate()).padStart(2, '0');
    return value.getFullYear() + '-' + month + '-' + day;
  }

  /** A changed filter: the first page again and new totals. */
  private filterChanged(): void {
    const filter = this.currentFilter();
    this.request.from = filter.from;
    this.request.to = filter.to;
    this.request.search = filter.search;
    this.request.paging.page = 1;
    this.loadPagedData();
    this.loadTotals();
  }

  private loadTotals(): void {
    this.api
      .totals(this.currentFilter())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (totals) => (this.totals = totals),
        error: () => (this.totals = null)
      });
  }
}