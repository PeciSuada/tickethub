import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EventPricesApiService } from '../../../../api-services/event-prices/event-prices-api.service';
import { EventPriceItemDto } from '../../../../api-services/event-prices/event-prices-api.model';
import { EventsApiService } from '../../../../api-services/events/events-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';

/** One row of the price list: the server data + the value being edited. */
interface PriceRow extends EventPriceItemDto {
  editPrice: number | null;
  isBusy: boolean;
}

/**
 * Price list of an own event (one price per seat category of the venue, in KM).
 * The backend accepts the calls only for an event of the logged-in organizer.
 */
@Component({
  selector: 'app-event-prices',
  standalone: false,
  templateUrl: './event-prices.component.html',
  styleUrl: './event-prices.component.scss'
})
export class EventPricesComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private api = inject(EventPricesApiService);
  private eventsApi = inject(EventsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);
  private destroyRef = inject(DestroyRef);

  /** same as EventPriceEntity.Constraints.MaxPrice on the backend */
  readonly maxPrice = 100000;

  eventId = 0;
  eventTitle = '';
  rows: PriceRow[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  displayedColumns: string[] = ['category', 'seats', 'price', 'actions'];

  ngOnInit(): void {
    this.eventId = Number(this.route.snapshot.paramMap.get('id'));

    this.eventsApi
      .getById(this.eventId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (event) => (this.eventTitle = event.title),
        error: (err) => (this.errorMessage = getErrorMessage(err))
      });

    this.load();
  }

  private load(): void {
    this.isLoading = true;

    this.api
      .list(this.eventId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => {
          this.rows = items.map((item) => ({ ...item, editPrice: item.price, isBusy: false }));
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this.errorMessage = getErrorMessage(err);
        }
      });
  }

  isValid(row: PriceRow): boolean {
    const value = row.editPrice;
    return value !== null && value > 0 && value <= this.maxPrice && Math.round(value * 100) / 100 === value;
  }

  save(row: PriceRow): void {
    if (!this.isValid(row) || row.isBusy) {
      return;
    }

    row.isBusy = true;
    this.api.set(this.eventId, row.seatCategoryId, { price: row.editPrice! }).subscribe({
      next: () => {
        row.isBusy = false;
        row.price = row.editPrice;
        this.toaster.success(this.translate.instant('EVENT_PRICES.MESSAGES.SAVED'));
      },
      // the server explains why (for example: the event is cancelled)
      error: (err) => {
        row.isBusy = false;
        this.toaster.error(getErrorMessage(err));
      }
    });
  }

  remove(row: PriceRow): void {
    if (row.isBusy) {
      return;
    }

    this.dialogHelper
      .confirm('EVENT_PRICES.CONFIRM_TITLE', 'EVENT_PRICES.CONFIRM_REMOVE', undefined, 'delete')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => {
        if (result?.button === DialogButton.YES) {
          this.doRemove(row);
        }
      });
  }

  private doRemove(row: PriceRow): void {
    if (row.isBusy) {
      return;
    }

    row.isBusy = true;
    this.api.remove(this.eventId, row.seatCategoryId).subscribe({
      next: () => {
        row.isBusy = false;
        row.price = null;
        row.editPrice = null;
        this.toaster.success(this.translate.instant('EVENT_PRICES.MESSAGES.REMOVED'));
      },
      error: (err) => {
        row.isBusy = false;
        this.toaster.error(getErrorMessage(err));
      }
    });
  }
}