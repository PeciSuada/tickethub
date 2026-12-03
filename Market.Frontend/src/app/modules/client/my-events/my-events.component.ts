import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { filter, switchMap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { EventsApiService } from '../../../api-services/events/events-api.service';
import {
  EVENT_STATUS_OPTIONS,
  EventListItemDto,
  EventLookupItemDto,
  eventStatusKey,
  EventStatus,
  ListMyEventsRequest
} from '../../../api-services/events/events-api.model';
import { parseServerUtc } from '../../../core/forms/local-datetime';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';

/**
 * "My events" of the logged-in organizer (/client/my-events).
 * The backend returns only the events of the organizer from the access token (GET /Events/mine),
 * so there is no organizer filter here that could be changed in the browser.
 */
@Component({
  selector: 'app-my-events',
  standalone: false,
  templateUrl: './my-events.component.html',
  styleUrl: './my-events.component.scss'
})
export class MyEventsComponent
  extends BaseListPagedComponent<EventListItemDto, ListMyEventsRequest>
  implements OnInit
{
  private api = inject(EventsApiService);
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);

  displayedColumns: string[] = ['image', 'title', 'startsAt', 'venue', 'status', 'actions'];
  statusOptions = EVENT_STATUS_OPTIONS;
  categories: EventLookupItemDto[] = [];

  readonly statusKey = eventStatusKey;
  readonly asDate = parseServerUtc;
  readonly EventStatus = EventStatus;

  constructor() {
    super();
    this.request = new ListMyEventsRequest();
  }

  ngOnInit(): void {
    this.api.lookups().subscribe({
      next: (lookups) => (this.categories = lookups.categories),
      error: (err) => console.error('Load lookups error:', err)
    });
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.listMine(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('EVENTS.MESSAGES.ERROR_LOAD_LIST'));
        console.error('Load my events error:', err);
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

  onCategoryChange(categoryId: number | null): void {
    this.request.eventCategoryId = categoryId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  deleteEvent(event: EventListItemDto): void {
    this.dialogHelper
      .confirm('EVENTS.DELETE_TITLE', 'EVENTS.DELETE_MESSAGE')
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        switchMap(() => this.api.delete(event.id))
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('EVENTS.MESSAGES.DELETED'));
          this.loadPagedData();
        },
        // the server explains why (for example: only a draft can be deleted)
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }
}