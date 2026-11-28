import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { OrganizersApiService } from '../../../api-services/organizers/organizers-api.service';
import {
  GetMyOrganizerProfileQueryDto,
  UpdateMyOrganizerProfileCommand
} from '../../../api-services/organizers/organizers-api.model';
import { ToasterService } from '../../../core/services/toaster.service';
import { applyServerErrors } from '../../../core/forms/server-errors';

/** Typed profile form (same limits as OrganizerEntity.Constraints on the backend). */
interface OrganizerProfileForm {
  displayName: FormControl<string>;
  description: FormControl<string>;
  contactEmail: FormControl<string>;
  phoneNumber: FormControl<string>;
  websiteUrl: FormControl<string>;
}

/**
 * The organizer edits only the own profile. The backend finds the profile by the user from the
 * access token (GET and PUT /Organizers/me), so there is no id that could be changed in the browser.
 */
@Component({
  selector: 'app-organizer-profile',
  standalone: false,
  templateUrl: './organizer-profile.component.html',
  styleUrl: './organizer-profile.component.scss'
})
export class OrganizerProfileComponent implements OnInit {
  private api = inject(OrganizersApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly displayNameMaxLength = 150;
  readonly descriptionMaxLength = 2000;
  readonly contactEmailMaxLength = 200;
  readonly phoneNumberMaxLength = 30;
  readonly websiteUrlMaxLength = 200;

  form?: FormGroup<OrganizerProfileForm>;
  userEmail = '';
  isLoading = false;
  isSaving = false;
  /** general error message from the backend (shown above the fields) */
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    this.isLoading = true;

    this.api.getMine().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (profile) => {
        this.userEmail = profile.userEmail;
        this.form = this.createForm(profile);
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = this.translate.instant('ORGANIZER_PROFILE.MESSAGES.ERROR_LOAD');
        console.error('Load organizer profile error:', err);
      }
    });
  }

  private createForm(profile: GetMyOrganizerProfileQueryDto): FormGroup<OrganizerProfileForm> {
    return new FormGroup<OrganizerProfileForm>({
      displayName: new FormControl(profile.displayName, {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.displayNameMaxLength)]
      }),
      description: new FormControl(profile.description ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.descriptionMaxLength)]
      }),
      contactEmail: new FormControl(profile.contactEmail ?? '', {
        nonNullable: true,
        validators: [Validators.email, Validators.maxLength(this.contactEmailMaxLength)]
      }),
      phoneNumber: new FormControl(profile.phoneNumber ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.phoneNumberMaxLength), Validators.pattern(/^[0-9+()\-\s/]*$/)]
      }),
      websiteUrl: new FormControl(profile.websiteUrl ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.websiteUrlMaxLength), Validators.pattern(/^(https?:\/\/\S+)?$/i)]
      })
    });
  }

  onSubmit(): void {
    if (!this.form || this.isSaving) {
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const form = this.form;
    this.isSaving = true;
    this.errorMessage = null;

    const command: UpdateMyOrganizerProfileCommand = {
      displayName: form.controls.displayName.value.trim(),
      description: this.emptyToNull(form.controls.description.value),
      contactEmail: this.emptyToNull(form.controls.contactEmail.value),
      phoneNumber: this.emptyToNull(form.controls.phoneNumber.value),
      websiteUrl: this.emptyToNull(form.controls.websiteUrl.value)
    };

    this.api.updateMine(command).subscribe({
      next: () => {
        this.isSaving = false;
        form.markAsPristine();
        this.toaster.success(this.translate.instant('ORGANIZER_PROFILE.MESSAGES.SUCCESS_UPDATE'));
      },
      error: (err) => {
        this.isSaving = false;
        // field errors go to mat-error, the general message above the form
        this.errorMessage = applyServerErrors(form, err);
        console.error('Update organizer profile error:', err);
      }
    });
  }

  private emptyToNull(value: string): string | null {
    const trimmed = value.trim();
    return trimmed === '' ? null : trimmed;
  }
}