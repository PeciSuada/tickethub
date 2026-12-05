import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { SettingsApiService } from '../../../api-services/settings/settings-api.service';
import { GetAppSettingsQueryDto } from '../../../api-services/settings/settings-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';

/** Control names are the property names of UpdateAppSettingsCommand, so applyServerErrors maps the server errors itself. */
interface SettingsForm {
  reservationDurationMinutes: FormControl<number | null>;
  refundDeadlineDays: FormControl<number | null>;
  maxSeatsPerReservation: FormControl<number | null>;
}

/**
 * Application settings (/admin/settings). The limits are the same as AppSettingEntity.Constraints on the backend;
 * the backend checks them again, so the browser is only the first line of defence.
 */
@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss'
})
export class AdminSettingsComponent extends BaseComponent implements OnInit {
  private api = inject(SettingsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly limits = {
    reservationMinutes: { min: 1, max: 120 },
    refundDays: { min: 0, max: 365 },
    maxSeats: { min: 1, max: 20 }
  };

  readonly form = new FormGroup<SettingsForm>({
    reservationDurationMinutes: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(this.limits.reservationMinutes.min),
      Validators.max(this.limits.reservationMinutes.max),
      Validators.pattern(/^\d+$/)
    ]),
    refundDeadlineDays: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(this.limits.refundDays.min),
      Validators.max(this.limits.refundDays.max),
      Validators.pattern(/^\d+$/)
    ]),
    maxSeatsPerReservation: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(this.limits.maxSeats.min),
      Validators.max(this.limits.maxSeats.max),
      Validators.pattern(/^\d+$/)
    ])
  });

  baseCurrency = '';
  isSaving = false;
  /** true when the settings could not be loaded (the form is then hidden and "retry" is shown) */
  loadFailed = false;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.startLoading();
    this.loadFailed = false;

    this.api
      .get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (settings) => {
          this.applyValues(settings);
          this.stopLoading();
        },
        error: (err) => {
          this.loadFailed = true;
          this.stopLoading(getErrorMessage(err));
        }
      });
  }

  onSubmit(): void {
    if (this.isSaving) {
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.isSaving = true;
    this.errorMessage = null;

    this.api
      .update({
        reservationDurationMinutes: value.reservationDurationMinutes!,
        refundDeadlineDays: value.refundDeadlineDays!,
        maxSeatsPerReservation: value.maxSeatsPerReservation!
      })
      .subscribe({
        next: () => {
          this.isSaving = false;
          this.form.markAsPristine();
          this.toaster.success(this.translate.instant('SETTINGS.MESSAGES.SAVED'));
        },
        error: (err) => {
          this.isSaving = false;
          // field errors go to mat-error, the general message above the form
          this.errorMessage = applyServerErrors(this.form, err);
        }
      });
  }

  private applyValues(settings: GetAppSettingsQueryDto): void {
    this.baseCurrency = settings.baseCurrency;
    this.form.reset({
      reservationDurationMinutes: settings.reservationDurationMinutes,
      refundDeadlineDays: settings.refundDeadlineDays,
      maxSeatsPerReservation: settings.maxSeatsPerReservation
    });
  }
}