import { Component, DestroyRef, effect, inject, input, signal, untracked } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subscription } from 'rxjs';
import { ReservationsApiService } from '../../../../api-services/reservations/reservations-api.service';
import { ReservationQuoteDto } from '../../../../api-services/reservations/reservations-api.model';
import { CurrencyService } from '../../../../core/services/currency/currency.service';

/**
 * Price of a reservation in another currency, calculated by the SERVER (GET /Reservations/{id}/quote)
 * with the exchange rate from the database. Shows the amount, the rate and the date of the rate.
 *
 * Currency of the quote: the one selected in the header; when KM is selected, EUR (the KM is pegged to the euro).
 * The quote is loaded again when the reservation or the selected currency changes.
 */
@Component({
  selector: 'app-reservation-quote',
  standalone: false,
  templateUrl: './reservation-quote.component.html',
  styleUrl: './reservation-quote.component.scss'
})
export class ReservationQuoteComponent {
  private api = inject(ReservationsApiService);
  private currency = inject(CurrencyService);
  private destroyRef = inject(DestroyRef);

  readonly reservationId = input.required<number>();

  readonly quote = signal<ReservationQuoteDto | null>(null);
  readonly failed = signal(false);

  private request: Subscription | null = null;

  constructor() {
    this.currency.ensureLoaded();

    effect(() => {
      const id = this.reservationId();
      const code = this.currency.isBaseSelected() ? 'EUR' : this.currency.selected().code;
      untracked(() => this.load(id, code));
    });
  }

  private load(id: number, code: string): void {
    this.request?.unsubscribe();
    this.failed.set(false);

    this.request = this.api
      .quote(id, code)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (quote) => this.quote.set(quote),
        error: () => {
          // e.g. the currency has no rate yet or the reservation just expired: the card stays usable without it
          this.quote.set(null);
          this.failed.set(true);
        }
      });
  }
}