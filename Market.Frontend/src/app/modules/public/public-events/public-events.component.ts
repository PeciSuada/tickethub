import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { MatDatepickerInputEvent } from '@angular/material/datepicker';
import { ActivatedRoute, Params, Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, map, Subscription } from 'rxjs';
import { PublicEventsApiService } from '../../../api-services/events/public-events-api.service';
import {
  ListPublicEventsRequest,
  PublicEventListItemDto
} from '../../../api-services/events/public-events-api.model';
import { EventLookupItemDto } from '../../../api-services/events/events-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * Public list of events (/events, no login).
 *
 * The filters are in the address: /events?search=rock&categoryId=2&cityId=1&from=2026-12-20&to=2026-12-31.
 * The address is the source of truth: a link, a refresh and back/forward give the same result.
 * The form fields only change the address, and a change of the address loads the data.
 */
@Component({
  selector: 'app-public-events',
  standalone: false,
  templateUrl: './public-events.component.html',
  styleUrl: './public-events.component.scss'
})
export class PublicEventsComponent
  extends BaseListPagedComponent<PublicEventListItemDto, ListPublicEventsRequest>
  implements OnInit
{
  private eventsApi = inject(PublicEventsApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly categoryControl = new FormControl<number | null>(null);
  readonly cityControl = new FormControl<number | null>(null);
  readonly fromControl = new FormControl<Date | null>(null);
  readonly toControl = new FormControl<Date | null>(null);

  categories: EventLookupItemDto[] = [];
  cities: EventLookupItemDto[] = [];

  /** the request in progress: a new request cancels it (an older answer must not overwrite a newer one) */
  private loadSubscription?: Subscription;

  constructor() {
    super();
    this.request = new ListPublicEventsRequest();
  }

  get hasFilters(): boolean {
    const r = this.request;
    return !!(r.search || r.eventCategoryId || r.cityId || r.from || r.to);
  }

  ngOnInit(): void {
    this.loadFilters();

    // 1) address -> filters -> loading
    this.route.queryParamMap
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((params) => {
        const search = params.get('search') ?? '';
        const categoryId = toPositiveInt(params.get('categoryId'));
        const cityId = toPositiveInt(params.get('cityId'));
        const from = parseDay(params.get('from'));
        const to = parseDay(params.get('to'));

        // emitEvent: false -> does not start the valueChanges below (no loop address <-> form)
        this.searchControl.setValue(search, { emitEvent: false });
        this.categoryControl.setValue(categoryId, { emitEvent: false });
        this.cityControl.setValue(cityId, { emitEvent: false });
        this.fromControl.setValue(from, { emitEvent: false });
        this.toControl.setValue(to, { emitEvent: false });

        this.request.search = search || null;
        this.request.eventCategoryId = categoryId;
        this.request.cityId = cityId;
        // the chosen days are local days: from = start of the first day, to = start of the day AFTER the last day
        this.request.from = from ? from.toISOString() : null;
        this.request.to = to ? addDays(to, 1).toISOString() : null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    // 2) typing in the search -> address (only after the user stops for 400 ms)
    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((search) => this.updateUrl({ search: search || null }));

    // 3) dropdowns -> address
    this.categoryControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((categoryId) => this.updateUrl({ categoryId }));

    this.cityControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((cityId) => this.updateUrl({ cityId }));
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.loadSubscription?.unsubscribe();
    this.loadSubscription = this.eventsApi
      .list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  /** (dateChange) of the date pickers: a complete date (or an emptied field) changes the address. */
  onDateChange(which: 'from' | 'to', event: MatDatepickerInputEvent<Date>): void {
    const value = event.value ? formatDay(event.value) : null;
    this.updateUrl(which === 'from' ? { from: value } : { to: value });
  }

  clearFilters(): void {
    this.updateUrl({ search: null, categoryId: null, cityId: null, from: null, to: null });
  }

  private loadFilters(): void {
    this.eventsApi
      .filters()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (filters) => {
          this.categories = filters.categories;
          this.cities = filters.cities;
        },
        // without the dropdown data the list still works, the dropdowns are only empty
        error: (err) => console.error('Load event filters error:', err)
      });
  }

  /** null in queryParams removes the parameter from the address. replaceUrl: typing does not fill the history. */
  private updateUrl(queryParams: Params): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams,
      queryParamsHandling: 'merge',
      replaceUrl: true
    });
  }
}

function toPositiveInt(value: string | null): number | null {
  const n = Number(value);
  return value && Number.isInteger(n) && n > 0 ? n : null;
}

/** "2026-12-20" -> local date 20.12.2026 (null for anything else, e.g. a hand-written wrong address) */
function parseDay(value: string | null): Date | null {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value ?? '');
  if (!match) {
    return null;
  }
  const [year, month, day] = [Number(match[1]), Number(match[2]), Number(match[3])];
  const date = new Date(year, month - 1, day);
  const valid = date.getFullYear() === year && date.getMonth() === month - 1 && date.getDate() === day;
  return valid ? date : null;
}

/** local date -> "2026-12-20" (not toISOString: that one would shift the day because of the time zone) */
function formatDay(date: Date): string {
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${date.getFullYear()}-${month}-${day}`;
}

function addDays(date: Date, days: number): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate() + days);
}