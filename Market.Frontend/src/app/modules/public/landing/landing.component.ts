import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { PublicEventsApiService } from '../../../api-services/events/public-events-api.service';
import {
  ListPublicEventsRequest,
  PublicEventListItemDto
} from '../../../api-services/events/public-events-api.model';
import { EventLookupItemDto } from '../../../api-services/events/events-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * Home page of the public area (route '' inside PublicLayoutComponent).
 *
 * Shows a hero with a quick search, the event categories, the next events and a short
 * "how it works". The quick search only builds the address of the event list:
 * /events?search=rock&cityId=1 (the list reads its filters from the address).
 */
@Component({
  selector: 'app-landing',
  standalone: false,
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.scss'
})
export class LandingComponent extends BaseComponent implements OnInit {
  private eventsApi = inject(PublicEventsApiService);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);
  protected currentUser = inject(CurrentUserService);

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly cityControl = new FormControl<number | null>(null);

  events: PublicEventListItemDto[] = [];
  categories: EventLookupItemDto[] = [];
  cities: EventLookupItemDto[] = [];

  /** words of the yellow strip: the real categories, or a default list while they load */
  get marqueeWords(): string[] {
    const names = this.categories.map((c) => c.name);
    const words = names.length > 0 ? names : ['Koncerti', 'Sport', 'Pozori\u0161te', 'Festivali', 'Komedija', 'Kino'];
    // the list is doubled, so the animation can loop without a gap
    return [...words, ...words, ...words, ...words];
  }

  ngOnInit(): void {
    this.loadEvents();
    this.loadFilters();
  }

  loadEvents(): void {
    this.startLoading();

    const request = new ListPublicEventsRequest();
    request.paging.pageSize = 6;

    this.eventsApi
      .list(request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.events = response.items;
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  search(): void {
    const search = this.searchControl.value.trim();
    this.router.navigate(['/events'], {
      queryParams: { search: search || null, cityId: this.cityControl.value }
    });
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
        // the page works without them, only the chips and the city list stay empty
        error: (err) => console.error('Load event filters error:', err)
      });
  }
}