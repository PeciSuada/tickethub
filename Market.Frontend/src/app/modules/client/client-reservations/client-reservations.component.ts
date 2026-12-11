import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { interval } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { ReservationDetailsDto } from '../../../api-services/reservations/reservations-api.model';
import { ToasterService } from '../../../core/services/toaster.service';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';

/**
 * My reservations (/client/reservations): all active reservations of the buyer, with a live countdown
 * and "Cancel" (after a confirmation). The backend returns only the reservations of the logged-in buyer.
 */
@Component({
  selector: 'app-client-reservations',
  standalone: false,
  templateUrl: './client-reservations.component.html',
  styleUrl: './client-reservations.component.scss'
})
export class ClientReservationsComponent implements OnInit {
  private api = inject(ReservationsApiService);
  private dialogs = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  items: ReservationDetailsDto[] = [];
  isLoading = false;
  errorMessage = '';

  /** id of the reservation whose cancel request is running (its button is disabled) */
  busyId: number | null = null;

  /** "now" for the countdown, moved every second */
  private now = Date.now();

  ngOnInit(): void {
    this.load();

    interval(1000)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.now = Date.now();
        this.dropExpired();
      });
  }

  load(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.api
      .mine()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (list) => {
          this.items = list;
          this.isLoading = false;
        },
        error: (err) => {
          this.errorMessage = getErrorMessage(err);
          this.isLoading = false;
        }
      });
  }

  /** time left as mm:ss */
  remainingText(reservation: ReservationDetailsDto): string {
    const leftMs = Date.parse(reservation.expiresAtUtc) - this.now;
    const totalSeconds = Math.max(0, Math.ceil(leftMs / 1000));
    const minutes = Math.floor(totalSeconds / 60);
    const seconds = totalSeconds % 60;
    return String(minutes).padStart(2, '0') + ':' + String(seconds).padStart(2, '0');
  }

  /** Asks first: the seats go back to the other buyers at once. */
  cancel(reservation: ReservationDetailsDto): void {
    if (this.busyId !== null) {
      return;
    }

    this.dialogs
      .confirm('RESERVATION.CONFIRM_TITLE', 'RESERVATION.CONFIRM_CANCEL', undefined, 'event_busy')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => {
        if (result?.button === DialogButton.YES) {
          this.doCancel(reservation);
        }
      });
  }

  private doCancel(reservation: ReservationDetailsDto): void {
    this.busyId = reservation.id;

    this.api
      .cancel(reservation.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.busyId = null;
          this.items = this.items.filter((r) => r.id !== reservation.id);
          this.toaster.success(this.translate.instant('RESERVATION.MESSAGES.CANCELLED'));
        },
        error: (err) => {
          this.busyId = null;
          this.toaster.error(getErrorMessage(err));
          // it may have expired in the meantime: show the real state
          this.load();
        }
      });
  }

  /** A reservation whose time ran out disappears from the list (the server frees the seats). */
  private dropExpired(): void {
    const left = this.items.filter((r) => Date.parse(r.expiresAtUtc) > this.now);
    if (left.length !== this.items.length) {
      this.items = left;
      this.toaster.warning(this.translate.instant('RESERVATION.MESSAGES.EXPIRED'));
    }
  }
}