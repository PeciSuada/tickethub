import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DashboardApiService } from '../../../api-services/dashboard/dashboard-api.service';
import { DashboardDto, DashboardEventStatus } from '../../../api-services/dashboard/dashboard-api.model';
import { userErrorMessage } from '../../../core/forms/user-error-message';
import { TranslateService } from '@ngx-translate/core';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';

/**
 * Dashboard (/client/dashboard): sales, occupancy and revenue per event. The admin sees all events, the organizer
 * only his own (the backend decides by the token). Money is in KM.
 */
@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private api = inject(DashboardApiService);
  private i18n = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected readonly isAdmin = inject(CurrentUserService).isAdmin;
  protected readonly DashboardEventStatus = DashboardEventStatus;

  data: DashboardDto | null = null;
  loading = true;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.errorMessage = null;

    this.api
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.data = data;
          this.loading = false;
        },
        error: (err) => {
          this.errorMessage = userErrorMessage(err, this.i18n);
          this.loading = false;
        }
      });
  }
}