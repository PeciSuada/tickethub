import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import { TicketsApiService } from '../../../api-services/tickets/tickets-api.service';
import { ListMyTicketsRequest, TicketDto, TicketStatus } from '../../../api-services/tickets/tickets-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * My tickets (/client/tickets): all tickets of the buyer with the QR codes, search by event, filter by status and paging.
 * The backend returns only the tickets of the logged-in buyer.
 */
@Component({
  selector: 'app-my-tickets',
  standalone: false,
  templateUrl: './my-tickets.component.html',
  styleUrl: './my-tickets.component.scss'
})
export class MyTicketsComponent
  extends BaseListPagedComponent<TicketDto, ListMyTicketsRequest>
  implements OnInit
{
  private api = inject(TicketsApiService);
  private destroyRef = inject(DestroyRef);

  protected readonly TicketStatus = TicketStatus;

  readonly searchControl = new FormControl('', { nonNullable: true });
  /** null = all statuses */
  readonly statusControl = new FormControl<TicketStatus | null>(null);

  constructor() {
    super();
    this.request = new ListMyTicketsRequest();
  }

  ngOnInit(): void {
    this.initList();

    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((search) => {
        this.request.search = search || null;
        this.goToFirstPage();
      });

    this.statusControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((status) => {
      this.request.status = status;
      this.goToFirstPage();
    });
  }

  private goToFirstPage(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .mine(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }
}