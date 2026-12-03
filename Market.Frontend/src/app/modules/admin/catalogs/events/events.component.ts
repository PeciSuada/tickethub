import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { EventsApiService } from '../../../../api-services/events/events-api.service';
import {
  EVENT_STATUS_OPTIONS,
  EventListItemDto,
  eventStatusKey,
  EventStatus,
  ListAllEventsRequest
} from '../../../../api-services/events/events-api.model';
import { parseServerUtc } from '../../../../core/forms/local-datetime';

/**
 * Admin overview of the events of all organizers. Read only: an event is created and changed
 * only by its organizer (client area, /client/my-events), so there is no create, edit or delete here.
 */
@Component({
  selector: 'app-admin-events',
  standalone: false,
  templateUrl: './events.component.html',
  styleUrl: './events.component.scss'
})
export class EventsComponent
  extends BaseListPagedComponent<EventListItemDto, ListAllEventsRequest>
  implements OnInit
{
  private api = inject(EventsApiService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['image', 'title', 'organizer', 'startsAt', 'venue', 'status'];
  statusOptions = EVENT_STATUS_OPTIONS;

  readonly statusKey = eventStatusKey;
  readonly asDate = parseServerUtc;
  readonly EventStatus = EventStatus;

  constructor() {
    super();
    this.request = new ListAllEventsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.listAll(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('EVENTS.MESSAGES.ERROR_LOAD_LIST'));
        console.error('Load events error:', err);
      }
    });
  }

  onSearchChange(searchTerm: string): void {
    this.request.search = searchTerm;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStatusChange(status: EventStatus | null): void {
    this.request.status = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}