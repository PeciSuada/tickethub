import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { PublicEventsApiService } from '../../../api-services/events/public-events-api.service';
import { GetPublicEventDetailsQueryDto } from '../../../api-services/events/public-events-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { interval, Subscription } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { ReservationDetailsDto } from '../../../api-services/reservations/reservations-api.model';

/** One seat as the seat map shows it. */
interface SeatView {
  id: number;
  sectorName: string;
  rowLabel: string;
  number: number;
  /** color of the seat category (grey for a seat that cannot be sold) */
  color: string;
  textColor: string;
  categoryName: string;
  /** price in KM, null = no price */
  price: number | null;
  isTaken: boolean;
}

interface RowView {
  label: string;
  seats: SeatView[];
}

interface SectorView {
  id: number;
  name: string;
  rows: RowView[];
  freeCount: number;
}

const UNAVAILABLE_COLOR = '#cfd8dc';

/**
 * Event details and seat selection (/events/:id, no login).
 *
 * The server sends the sectors with their seats; here they are grouped into rows and drawn as a grid.
 * The buyer can choose several free seats up to the limit that the server sends (maxSeatsPerSelection).
 * The server checks every rule again when the seats are reserved; this page is only the choice.
 */
@Component({
  selector: 'app-public-event-details',
  standalone: false,
  templateUrl: './public-event-details.component.html',
  styleUrl: './public-event-details.component.scss'
})
export class PublicEventDetailsComponent extends BaseComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private eventsApi = inject(PublicEventsApiService);
  private destroyRef = inject(DestroyRef);
  private router = inject(Router);
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);
  private auth = inject(AuthFacadeService);
  private reservationsApi = inject(ReservationsApiService);
  private dialogs = inject(DialogHelperService);

  details: GetPublicEventDetailsQueryDto | null = null;
  sectors: SectorView[] = [];

  /** chosen seats in the order of choosing */
  selected: SeatView[] = [];

  /** true after the buyer tried to choose more seats than allowed (the hint is shown until the choice changes) */
  limitHit = false;

  /** the active reservation of the logged-in buyer for this event (null = none) */
  reservation: ReservationDetailsDto | null = null;

  /** true while the reserve or cancel request is running */
  saving = false;

  /** time left of the reservation as mm:ss */
  remainingText = '';

  private countdown: Subscription | null = null;

  get isLoggedIn(): boolean {
    return this.auth.isAuthenticated();
  }

  get maxSeats(): number {
    return this.details?.maxSeatsPerSelection ?? 0;
  }

  /** total in KM (the money pipe shows it in the currency that the buyer selected) */
  get total(): number {
    return this.selected.reduce((sum, seat) => sum + (seat.price ?? 0), 0);
  }

  ngOnInit(): void {
    // paramMap (not snapshot): the component stays alive when only the id in the address changes
    this.route.paramMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      const id = Number(params.get('id'));
      this.load(id);
    });
  }

  load(id: number): void {
    this.startLoading();
    this.details = null;
    this.reservation = null;
    this.stopCountdown();
    this.sectors = [];
    this.selected = [];
    this.limitHit = false;

    if (!Number.isInteger(id) || id <= 0) {
      this.stopLoading('Invalid event.');
      return;
    }

    this.eventsApi
      .details(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (details) => {
          this.details = details;
          this.sectors = this.buildSectors(details);
          this.loadActiveReservation(details.id);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  isAvailable(seat: SeatView): boolean {
    return !seat.isTaken && seat.price !== null;
  }

  isSelected(seat: SeatView): boolean {
    return this.selected.some((s) => s.id === seat.id);
  }

  toggle(seat: SeatView): void {
    if (this.reservation || this.saving || !this.isAvailable(seat)) {
      return;
    }

    if (this.isSelected(seat)) {
      this.selected = this.selected.filter((s) => s.id !== seat.id);
      this.limitHit = false;
      return;
    }

    if (this.selected.length >= this.maxSeats) {
      this.limitHit = true;
      return;
    }

    this.selected = [...this.selected, seat];
    this.limitHit = false;
  }

  /** Holds the chosen seats. A visitor without a login is sent to the login page and comes back here. */
  reserve(): void {
    if (!this.details || this.selected.length === 0 || this.saving) {
      return;
    }

    if (!this.isLoggedIn) {
      this.router.navigate(['/auth/login'], { queryParams: { returnUrl: '/events/' + this.details.id } });
      return;
    }

    this.saving = true;
    this.reservationsApi
      .create({ eventId: this.details.id, seatIds: this.selected.map((s) => s.id) })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (reservation) => {
          this.saving = false;
          this.reservation = reservation;
          this.selected = [];
          this.limitHit = false;
          this.startCountdown();
          this.toaster.success(this.translate.instant('RESERVATION.MESSAGES.CREATED'));
          this.refreshDetails();
        },
        error: (err) => {
          this.saving = false;
          this.toaster.error(getErrorMessage(err));
          // somebody may have taken a seat: show the current state of the map
          this.refreshDetails();
        }
      });
  }

  /** Asks first: the seats go back to the other buyers at once. */
  cancelReservation(): void {
    if (!this.reservation || this.saving) {
      return;
    }

    this.dialogs
      .confirm('RESERVATION.CONFIRM_TITLE', 'RESERVATION.CONFIRM_CANCEL', undefined, 'event_busy')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => {
        if (result?.button === DialogButton.YES) {
          this.doCancelReservation();
        }
      });
  }

  private doCancelReservation(): void {
    if (!this.reservation || this.saving) {
      return;
    }

    this.saving = true;
    this.reservationsApi
      .cancel(this.reservation.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.saving = false;
          this.stopCountdown();
          this.reservation = null;
          this.toaster.success(this.translate.instant('RESERVATION.MESSAGES.CANCELLED'));
          this.refreshDetails();
        },
        error: (err) => {
          this.saving = false;
          this.toaster.error(getErrorMessage(err));
          this.loadActiveReservation(this.details?.id ?? 0);
        }
      });
  }

  /** The own active reservation is shown after a reload of the page (only for a logged-in buyer). */
  private loadActiveReservation(eventId: number): void {
    if (!this.isLoggedIn || eventId <= 0) {
      return;
    }

    this.reservationsApi
      .active(eventId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (reservation) => {
          this.reservation = reservation;
          if (reservation) {
            this.startCountdown();
          } else {
            this.stopCountdown();
          }
        },
        error: () => {
          // the seat map still works without it
        }
      });
  }

  /** Loads the event again without the spinner: taken seats change while the page is open. */
  private refreshDetails(): void {
    const id = this.details?.id;
    if (!id) {
      return;
    }

    this.eventsApi
      .details(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (details) => {
          this.details = details;
          this.sectors = this.buildSectors(details);

          // keep only the chosen seats that are still free
          const free = new Map<number, SeatView>();
          for (const sector of this.sectors) {
            for (const row of sector.rows) {
              for (const seat of row.seats) {
                if (this.isAvailable(seat)) {
                  free.set(seat.id, seat);
                }
              }
            }
          }
          this.selected = this.selected
            .map((s) => free.get(s.id))
            .filter((s): s is SeatView => !!s);
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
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
      // time ran out: the server frees the seats, the page shows them as free again
      this.stopCountdown();
      this.reservation = null;
      this.toaster.warning(this.translate.instant('RESERVATION.MESSAGES.EXPIRED'));
      this.refreshDetails();
      return;
    }

    const totalSeconds = Math.ceil(leftMs / 1000);
    const minutes = Math.floor(totalSeconds / 60);
    const seconds = totalSeconds % 60;
    this.remainingText = String(minutes).padStart(2, '0') + ':' + String(seconds).padStart(2, '0');
  }

  clearSelection(): void {
    this.selected = [];
    this.limitHit = false;
  }

  private buildSectors(details: GetPublicEventDetailsQueryDto): SectorView[] {
    const categories = new Map(details.categories.map((c) => [c.seatCategoryId, c]));

    return details.sectors.map((sector) => {
      const rows: RowView[] = [];

      // the server sends the seats ordered by row and number: a new row starts when the label changes
      for (const seat of sector.seats) {
        const category = categories.get(seat.seatCategoryId);
        const color = category?.colorHex ?? UNAVAILABLE_COLOR;

        const view: SeatView = {
          id: seat.id,
          sectorName: sector.name,
          rowLabel: seat.rowLabel,
          number: seat.number,
          color,
          textColor: contrastColor(color),
          categoryName: category?.name ?? '',
          price: seat.price,
          isTaken: seat.isTaken
        };

        let row = rows[rows.length - 1];
        if (!row || row.label !== seat.rowLabel) {
          row = { label: seat.rowLabel, seats: [] };
          rows.push(row);
        }
        row.seats.push(view);
      }

      const freeCount = rows.reduce((sum, r) => sum + r.seats.filter((s) => this.isAvailable(s)).length, 0);
      return { id: sector.id, name: sector.name, rows, freeCount };
    });
  }
}

/** black or white text, whichever is easier to read on the seat color */
function contrastColor(hex: string): string {
  const match = /^#([0-9a-f]{6})$/i.exec(hex);
  if (!match) {
    return '#ffffff';
  }
  const value = parseInt(match[1], 16);
  const r = (value >> 16) & 255;
  const g = (value >> 8) & 255;
  const b = value & 255;
  return (r * 299 + g * 587 + b * 114) / 1000 > 150 ? '#000000' : '#ffffff';
}