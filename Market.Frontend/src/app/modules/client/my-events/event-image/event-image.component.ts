import { Component, DestroyRef, EventEmitter, inject, Input, Output } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { TranslateService } from '@ngx-translate/core';
import { filter, switchMap, tap } from 'rxjs';
import { EventsApiService } from '../../../../api-services/events/events-api.service';
import { ErrorDto } from '../../../../core/models/error-dto';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';

/** Same rules as on the backend (UploadEventImageCommandValidator). */
const ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/webp'];
const MAX_SIZE_BYTES = 2 * 1024 * 1024;

/**
 * Upload of the event poster (multipart/form-data), the same flow as the product image of the starter:
 * 1. the type and the size are checked in the browser (quick message, nothing is sent)
 * 2. preview of the chosen image before sending (URL.createObjectURL)
 * 3. POST /Events/{id}/image with the field "file"; the server checks again (also the file signature)
 * 4. DELETE /Events/{id}/image removes the image
 * The backend accepts the upload only for an event of the logged-in organizer.
 */
@Component({
  selector: 'app-event-image',
  standalone: false,
  templateUrl: './event-image.component.html',
  styleUrl: './event-image.component.scss'
})
export class EventImageComponent {
  @Input({ required: true }) eventId!: number;
  /** current image from the server (relative path) or null */
  @Input() imageUrl: string | null = null;
  @Output() imageUrlChange = new EventEmitter<string | null>();

  private api = inject(EventsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);

  readonly accept = ALLOWED_TYPES.join(',');
  readonly maxSizeMb = MAX_SIZE_BYTES / 1024 / 1024;

  selectedFile: File | null = null;
  previewUrl: string | null = null;
  /** error of the check in the browser or from the server (field "file") */
  fileError: string | null = null;
  isBusy = false;

  constructor() {
    // the object URL keeps the file in memory until it is released
    inject(DestroyRef).onDestroy(() => this.clearSelection());
  }

  onFileSelected(input: HTMLInputElement): void {
    const file = input.files?.[0] ?? null;
    // the same file can be chosen again (otherwise "change" would not fire)
    input.value = '';
    this.clearSelection();

    if (!file) {
      return;
    }
    if (!ALLOWED_TYPES.includes(file.type)) {
      this.fileError = this.translate.instant('VALIDATION.FILE_TYPE', { types: 'JPG, PNG, WEBP' });
      return;
    }
    if (file.size > MAX_SIZE_BYTES) {
      this.fileError = this.translate.instant('VALIDATION.FILE_SIZE', { max: this.maxSizeMb });
      return;
    }

    this.selectedFile = file;
    this.previewUrl = URL.createObjectURL(file);
  }

  upload(): void {
    if (!this.selectedFile || this.isBusy) {
      return;
    }

    this.isBusy = true;
    this.api.uploadImage(this.eventId, this.selectedFile).subscribe({
      next: ({ imageUrl }) => {
        this.isBusy = false;
        this.clearSelection();
        this.imageUrlChange.emit(imageUrl);
        this.toaster.success(this.translate.instant('EVENTS.IMAGE.UPLOADED'));
      },
      error: (err: HttpErrorResponse) => {
        this.isBusy = false;
        const fileFieldError = (err.error as Partial<ErrorDto> | null)?.errors?.find(
          (e) => e.field?.toLowerCase() === 'file'
        );
        this.fileError = fileFieldError?.message ?? getErrorMessage(err);
      }
    });
  }

  cancelSelection(): void {
    this.clearSelection();
  }

  remove(): void {
    this.dialogHelper
      .confirm('EVENTS.IMAGE.DELETE_TITLE', 'EVENTS.IMAGE.DELETE_MESSAGE')
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        tap(() => (this.isBusy = true)),
        switchMap(() => this.api.deleteImage(this.eventId))
      )
      .subscribe({
        next: () => {
          this.isBusy = false;
          this.imageUrlChange.emit(null);
          this.toaster.success(this.translate.instant('EVENTS.IMAGE.DELETED'));
        },
        error: (err: HttpErrorResponse) => {
          this.isBusy = false;
          this.fileError = getErrorMessage(err);
        }
      });
  }

  private clearSelection(): void {
    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
    }
    this.previewUrl = null;
    this.selectedFile = null;
    this.fileError = null;
  }
}