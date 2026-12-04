import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { PublicEventsApiService } from '../../../api-services/events/public-events-api.service';
import { GetPublicEventDetailsQueryDto } from '../../../api-services/events/public-events-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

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

  details: GetPublicEventDetailsQueryDto | null = null;
  sectors: SectorView[] = [];

  /** chosen seats in the order of choosing */
  selected: SeatView[] = [];

  /** true after the buyer tried to choose more seats than allowed (the hint is shown until the choice changes) */
  limitHit = false;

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
    if (!this.isAvailable(seat)) {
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