import { Component, DestroyRef, effect, inject, OnInit, untracked } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { interval, Subscription } from 'rxjs';
import { CheckoutApiService } from '../../../api-services/checkout/checkout-api.service';
import { CheckoutPreviewDto } from '../../../api-services/checkout/checkout-api.model';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { ReservationDetailsDto } from '../../../api-services/reservations/reservations-api.model';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { CurrencyService } from '../../../core/services/currency/currency.service';
import { ToasterService } from '../../../core/services/toaster.service';

/** 13 to 19 digits (spaces and dashes allowed) and a correct check digit (Luhn). The server checks it again. */
function cardNumberValidator(control: AbstractControl): ValidationErrors | null {
  const raw = String(control.value ?? '');
  if (!raw) {
    return null;
  }

  const digits = raw.replace(/[\s-]/g, '');
  if (!/^\d{13,19}$/.test(digits)) {
    return { cardNumber: true };
  }

  let sum = 0;
  let doubleIt = false;
  for (let i = digits.length - 1; i >= 0; i--) {
    let d = Number(digits[i]);
    if (doubleIt) {
      d *= 2;
      if (d > 9) {
        d -= 9;
      }
    }
    sum += d;
    doubleIt = !doubleIt;
  }

  return sum % 10 === 0 ? null : { cardNumber: true };
}

/**
 * Payment of a reservation (/client/checkout/:reservationId): the promo code, the currency and a (fake) card.
 * All amounts come from the server (GET /TicketOrders/preview); the page only shows them.
 */
@Component({
  selector: 'app-checkout',
  standalone: false,
  templateUrl: './checkout.component.html',
  styleUrl: './checkout.component.scss'
})
export class CheckoutComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private reservationsApi = inject(ReservationsApiService);
  private checkoutApi = inject(CheckoutApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  protected currencyService = inject(CurrencyService);

  reservation: ReservationDetailsDto | null = null;
  preview: CheckoutPreviewDto | null = null;
  previewError: string | null = null;

  /** the promo code that the server accepted (null = none) */
  appliedPromo: string | null = null;
  promoError: string | null = null;

  isLoading = false;
  errorMessage = '';
  isPaying = false;
  remainingText = '';

  private countdown: Subscription | null = null;
  private previewRequest: Subscription | null = null;

  readonly form = new FormGroup({
    /** '' = KM */
    currency: new FormControl('', { nonNullable: true }),
    promoCode: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(30)] }),
    cardNumber: new FormControl('', { nonNullable: true, validators: [Validators.required, cardNumberValidator] }),
    cardHolder: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] })
  });

  constructor() {
    // The currency selected in the header is the default currency of the payment.
    effect(() => {
      const selected = this.currencyService.selected();
      untracked(() => this.form.controls.currency.setValue(selected.isBase ? '' : selected.code));
    });
  }

  ngOnInit(): void {
    this.currencyService.ensureLoaded();

    this.form.controls.currency.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadPreview());

    this.destroyRef.onDestroy(() => this.stopCountdown());

    this.route.paramMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      this.loadReservation(Number(params.get('reservationId')));
    });
  }

  applyPromo(): void {
    const code = this.form.controls.promoCode.value.trim();
    this.promoError = null;
    this.appliedPromo = code || null;
    this.loadPreview();
  }

  removePromo(): void {
    this.form.controls.promoCode.setValue('');
    this.appliedPromo = null;
    this.promoError = null;
    this.loadPreview();
  }

  pay(): void {
    if (!this.reservation || this.isPaying) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.isPaying = true;

    this.checkoutApi
      .pay({
        reservationId: this.reservation.id,
        currency: value.currency || null,
        promoCode: this.appliedPromo,
        cardNumber: value.cardNumber,
        cardHolder: value.cardHolder.trim(),
        expectedAmount: this.preview?.amount ?? null
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.isPaying = false;
          this.stopCountdown();
          this.toaster.success(this.translate.instant('CHECKOUT.PAID'));
          this.router.navigate(['/client/orders', result.orderId]);
        },
        error: (err) => {
          this.isPaying = false;
          this.toaster.error(getErrorMessage(err));
          // the reservation may have expired or the price may have changed: show the current state
          this.loadPreview();
        }
      });
  }

  private loadReservation(id: number): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.reservation = null;
    this.preview = null;
    this.stopCountdown();

    this.reservationsApi
      .mine()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (list) => {
          this.reservation = list.find((r) => r.id === id) ?? null;
          if (!this.reservation) {
            this.isLoading = false;
            this.errorMessage = this.translate.instant('CHECKOUT.NOT_FOUND');
            return;
          }

          this.isLoading = false;
          this.startCountdown();
          this.loadPreview();
        },
        error: (err) => {
          this.isLoading = false;
          this.errorMessage = getErrorMessage(err);
        }
      });
  }

  private loadPreview(): void {
    if (!this.reservation) {
      return;
    }

    this.previewRequest?.unsubscribe();
    this.previewError = null;

    this.previewRequest = this.checkoutApi
      .preview(this.reservation.id, this.form.controls.currency.value || null, this.appliedPromo)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (preview) => (this.preview = preview),
        error: (err) => {
          if (this.appliedPromo) {
            // the code was refused (unknown, expired, used up, other event...): show the reason and price without it
            this.promoError = getErrorMessage(err);
            this.appliedPromo = null;
            this.loadPreview();
            return;
          }

          this.preview = null;
          this.previewError = getErrorMessage(err);
        }
      });
  }

  private startCountdown(): void {
    this.stopCountdown();
    this.updateRemaining();
    this.countdown = interval(1000)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.updateRemaining());
  }

  private stopCountdown(): void {
    this.countdown?.unsubscribe();
    this.countdown = null;
    this.remainingText = '';
  }

  private updateRemaining(): void {
    if (!this.reservation) {
      return;
    }

    const leftMs = Date.parse(this.reservation.expiresAtUtc) - Date.now();
    if (leftMs <= 0) {
      this.stopCountdown();
      this.toaster.warning(this.translate.instant('RESERVATION.MESSAGES.EXPIRED'));
      this.router.navigate(['/client/reservations']);
      return;
    }

    const totalSeconds = Math.ceil(leftMs / 1000);
    const minutes = Math.floor(totalSeconds / 60);
    const seconds = totalSeconds % 60;
    this.remainingText = String(minutes).padStart(2, '0') + ':' + String(seconds).padStart(2, '0');
  }
}