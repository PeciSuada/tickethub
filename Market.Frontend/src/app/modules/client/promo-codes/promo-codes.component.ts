import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  FormGroupDirective,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { debounceTime, distinctUntilChanged, filter, map, Observable, switchMap, tap } from 'rxjs';
import { PromoCodesApiService } from '../../../api-services/promo-codes/promo-codes-api.service';
import {
  ListPromoCodesRequest,
  PromoCodeDto,
  PromoCodeEventLookupDto,
  UpsertPromoCodeCommand
} from '../../../api-services/promo-codes/promo-codes-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { fromUtcDateIso, toUtcDateIso } from '../../../core/forms/utc-date';
import { AppValidators, CrossFieldErrorStateMatcher } from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';

interface PromoCodeForm {
  code: FormControl<string>;
  discountPercent: FormControl<number | null>;
  /** calendar day from the datepicker; sent to the API as UTC midnight */
  validFromUtc: FormControl<Date | null>;
  validToUtc: FormControl<Date | null>;
  maxUses: FormControl<number | null>;
  isActive: FormControl<boolean>;
  eventId: FormControl<number | null>;
}

/** Cross-field rule on the group: the last valid day cannot be before the first one (the same day is allowed). */
function validPeriod(group: AbstractControl): ValidationErrors | null {
  const from = group.get('validFromUtc')?.value as Date | null;
  const to = group.get('validToUtc')?.value as Date | null;
  return from && to && to < from ? { dateRange: true } : null;
}

/**
 * Promo codes (/client/promo-codes): the admin sees all codes, an organizer only his own.
 * The form (add / edit) and the table with search, filter and paging are on one page.
 * The rules (dates, max uses, event) are checked when a code is USED, see PromoCodeRules on the backend.
 */
@Component({
  selector: 'app-promo-codes',
  standalone: false,
  templateUrl: './promo-codes.component.html',
  styleUrl: './promo-codes.component.scss'
})
export class PromoCodesComponent
  extends BaseListPagedComponent<PromoCodeDto, ListPromoCodesRequest>
  implements OnInit
{
  private api = inject(PromoCodesApiService);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['code', 'discountPercent', 'period', 'uses', 'event', 'isActive', 'actions'];

  /** same as PromoCodeEntity.Constraints on the backend */
  readonly codeMaxLength = 30;

  readonly searchControl = new FormControl('', { nonNullable: true });
  /** null = all, true = active, false = inactive */
  readonly activeControl = new FormControl<boolean | null>(null);

  readonly periodMatcher = new CrossFieldErrorStateMatcher('dateRange');

  events: PromoCodeEventLookupDto[] = [];

  /** null = the form adds a new code, otherwise it edits the code with this id */
  editingId: number | null = null;
  isSaving = false;
  formError: string | null = null;

  readonly form = new FormGroup<PromoCodeForm>(
    {
      code: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(3),
          Validators.maxLength(this.codeMaxLength),
          Validators.pattern(/^[A-Za-z0-9_-]+$/)
        ]
      }),
      discountPercent: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(1),
        Validators.max(100),
        AppValidators.integer
      ]),
      validFromUtc: new FormControl<Date | null>(null),
      validToUtc: new FormControl<Date | null>(null),
      maxUses: new FormControl<number | null>(null, [
        Validators.min(1),
        Validators.max(1000000),
        AppValidators.integer
      ]),
      isActive: new FormControl(true, { nonNullable: true }),
      eventId: new FormControl<number | null>(null)
    },
    { validators: validPeriod }
  );

  constructor() {
    super();
    this.request = new ListPromoCodesRequest();
  }

  ngOnInit(): void {
    this.initList();
    this.loadEvents();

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

    this.activeControl.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((isActive) => {
      this.request.isActive = isActive;
      this.goToFirstPage();
    });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  /** The form fields are filled from the row of the table (the list already has all the fields). */
  startEdit(promo: PromoCodeDto): void {
    this.editingId = promo.id;
    this.formError = null;
    this.form.reset({
      code: promo.code,
      discountPercent: promo.discountPercent,
      validFromUtc: fromUtcDateIso(promo.validFromUtc),
      validToUtc: fromUtcDateIso(promo.validToUtc),
      maxUses: promo.maxUses,
      isActive: promo.isActive,
      eventId: promo.eventId
    });
  }

  cancelEdit(formDirective: FormGroupDirective): void {
    this.resetForm(formDirective);
  }

  save(formDirective: FormGroupDirective): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const command: UpsertPromoCodeCommand = {
      code: value.code.trim(),
      discountPercent: value.discountPercent ?? 0,
      validFromUtc: toUtcDateIso(value.validFromUtc),
      validToUtc: toUtcDateIso(value.validToUtc),
      maxUses: value.maxUses,
      isActive: value.isActive,
      eventId: value.eventId
    };

    const request$: Observable<unknown> =
      this.editingId !== null ? this.api.update(this.editingId, command) : this.api.create(command);

    this.isSaving = true;
    this.formError = null;

    request$.subscribe({
      next: () => {
        this.isSaving = false;
        this.toaster.success(this.translate.instant('PROMO_CODES.SAVED'));
        this.resetForm(formDirective);
        this.loadPagedData();
      },
      error: (err) => {
        this.isSaving = false;
        this.formError = applyServerErrors(this.form, err);
      }
    });
  }

  onDelete(promo: PromoCodeDto): void {
    this.dialogHelper
      .confirmDelete(promo.code)
      .pipe(
        filter((result) => result?.button === DialogButton.DELETE),
        tap(() => this.startLoading()),
        switchMap(() => this.api.delete(promo.id))
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('PROMO_CODES.DELETED'));
          this.loadPagedData();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  private resetForm(formDirective: FormGroupDirective): void {
    this.editingId = null;
    this.formError = null;
    formDirective.resetForm({
      code: '',
      discountPercent: null,
      validFromUtc: null,
      validToUtc: null,
      maxUses: null,
      isActive: true,
      eventId: null
    });
  }

  private loadEvents(): void {
    this.api
      .events()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (events) => (this.events = events),
        // the dropdown is optional, the form works without an event
        error: () => (this.events = [])
      });
  }

  private goToFirstPage(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}