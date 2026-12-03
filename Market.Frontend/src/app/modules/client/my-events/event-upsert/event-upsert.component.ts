import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EventsApiService } from '../../../../api-services/events/events-api.service';
import {
  EVENT_STATUS_OPTIONS,
  EventLookupItemDto,
  EventStatus,
  EventVenueLookupItemDto,
  GetMyEventByIdQueryDto,
  UpsertEventCommand
} from '../../../../api-services/events/events-api.model';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { fromLocalInputValue, toLocalInputValue } from '../../../../core/forms/local-datetime';
import { CrossFieldErrorStateMatcher } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/**
 * Typed event form. The control names are the field names of the API (startsAtUtc, endsAtUtc),
 * so applyServerErrors shows a server error under the right field.
 * The date and time controls hold the text of <input type="datetime-local"> (local time);
 * it is converted to UTC when the command is sent.
 */
interface EventForm {
  title: FormControl<string>;
  description: FormControl<string>;
  eventCategoryId: FormControl<number | null>;
  venueId: FormControl<number | null>;
  startsAtUtc: FormControl<string>;
  endsAtUtc: FormControl<string>;
  status: FormControl<EventStatus>;
}

/** CROSS-FIELD validator on the group: the end must be after the start. Same error key as the promotion form. */
function endAfterStart(group: AbstractControl): ValidationErrors | null {
  const start = group.get('startsAtUtc')?.value as string;
  const end = group.get('endsAtUtc')?.value as string;
  if (!start || !end) {
    return null;
  }
  return new Date(end).getTime() > new Date(start).getTime() ? null : { dateRange: true };
}

/**
 * Create and edit an own event (/client/my-events/add, /client/my-events/:id/edit).
 * The image is uploaded in a separate call, so it is available only for an existing event:
 * after saving a new event the page opens its edit form, where the poster can be added.
 */
@Component({
  selector: 'app-event-upsert',
  standalone: false,
  templateUrl: './event-upsert.component.html',
  styleUrl: './event-upsert.component.scss'
})
export class EventUpsertComponent
  extends BaseFormComponent<GetMyEventByIdQueryDto, FormGroup<EventForm>>
  implements OnInit
{
  private api = inject(EventsApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  /** same as EventEntity.Constraints on the backend */
  readonly titleMaxLength = 150;
  readonly descriptionMaxLength = 4000;

  /** the "End" field is in error also when the group error 'dateRange' is set */
  readonly dateRangeMatcher = new CrossFieldErrorStateMatcher('dateRange');

  eventId: number | null = null;
  imageUrl: string | null = null;
  categories: EventLookupItemDto[] = [];
  venues: EventVenueLookupItemDto[] = [];

  /** A new event starts as a draft: it can be published after the prices are entered. */
  get statusOptions() {
    return this.isEditMode
      ? EVENT_STATUS_OPTIONS
      : EVENT_STATUS_OPTIONS.filter((o) => o.value === EventStatus.Draft);
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    this.eventId = id ? Number(id) : null;

    this.form = this.createForm();
    this.loadLookups();
    this.initForm(this.eventId !== null);
  }

  private loadLookups(): void {
    this.api
      .lookups()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (lookups) => {
          this.categories = lookups.categories;
          this.venues = lookups.venues;
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }

  protected loadData(): void {
    this.startLoading();

    this.api
      .getById(this.eventId!)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (event) => {
          this.model = event;
          this.imageUrl = event.imageUrl;
          this.form.setValue({
            title: event.title,
            description: event.description ?? '',
            eventCategoryId: event.eventCategoryId,
            venueId: event.venueId,
            startsAtUtc: toLocalInputValue(event.startsAtUtc),
            endsAtUtc: toLocalInputValue(event.endsAtUtc),
            status: event.status as EventStatus
          });
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
          this.router.navigate(['/client/my-events']);
        }
      });
  }

  protected save(): void {
    if (this.isLoading) {
      return;
    }

    const value = this.form.getRawValue();
    const command: UpsertEventCommand = {
      title: value.title.trim(),
      description: value.description.trim() || null,
      startsAtUtc: fromLocalInputValue(value.startsAtUtc)!,
      endsAtUtc: fromLocalInputValue(value.endsAtUtc)!,
      eventCategoryId: value.eventCategoryId!,
      venueId: value.venueId!,
      status: value.status
    };

    this.startLoading();

    if (this.isEditMode) {
      this.api.update(this.eventId!, command).subscribe({
        next: () => {
          this.stopLoading();
          this.toaster.success(this.translate.instant('EVENTS.MESSAGES.UPDATED'));
          this.router.navigate(['/client/my-events']);
        },
        error: (err) => this.stopLoading(applyServerErrors(this.form, err))
      });
    } else {
      this.api.create(command).subscribe({
        next: (created) => {
          this.stopLoading();
          this.toaster.success(this.translate.instant('EVENTS.MESSAGES.CREATED'));
          // the image can be added only to an existing event: open its edit form
          this.router.navigate(['/client/my-events', created.id, 'edit']);
        },
        error: (err) => this.stopLoading(applyServerErrors(this.form, err))
      });
    }
  }

  onImageUrlChange(url: string | null): void {
    this.imageUrl = url;
  }

  private createForm(): FormGroup<EventForm> {
    return new FormGroup<EventForm>(
      {
        title: new FormControl('', {
          nonNullable: true,
          validators: [Validators.required, Validators.maxLength(this.titleMaxLength)]
        }),
        description: new FormControl('', {
          nonNullable: true,
          validators: [Validators.maxLength(this.descriptionMaxLength)]
        }),
        eventCategoryId: new FormControl<number | null>(null, [Validators.required]),
        venueId: new FormControl<number | null>(null, [Validators.required]),
        startsAtUtc: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        endsAtUtc: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        status: new FormControl(EventStatus.Draft, { nonNullable: true })
      },
      // CROSS-FIELD: validator on the GROUP, because it compares two fields
      { validators: endAfterStart }
    );
  }
}