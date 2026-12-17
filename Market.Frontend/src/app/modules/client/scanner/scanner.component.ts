import { Component, DestroyRef, ElementRef, inject, NgZone, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import jsQR from 'jsqr';
import { TicketScansApiService } from '../../../api-services/ticket-scans/ticket-scans-api.service';
import {
  ScanEventDto,
  TicketScanOutcome,
  ValidateTicketResultDto
} from '../../../api-services/ticket-scans/ticket-scans-api.model';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';

/** One line of the list "last scans". */
interface ScanHistoryItem {
  at: Date;
  outcome: TicketScanOutcome;
  /** the first characters of the code (the whole code is not needed on the screen) */
  shortCode: string;
  seat: string;
}

/**
 * Scanner screen (/client/scanner, only the Scanner role): the scanner chooses the event, then scans the QR code with the
 * camera or types / pastes the code (a USB scanner types the code and presses Enter). The server decides: the ticket is
 * marked as used exactly once (POST /TicketScans/validate).
 */
@Component({
  selector: 'app-scanner',
  standalone: false,
  templateUrl: './scanner.component.html',
  styleUrl: './scanner.component.scss'
})
export class ScannerComponent implements OnInit, OnDestroy {
  private api = inject(TicketScansApiService);
  private destroyRef = inject(DestroyRef);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private zone = inject(NgZone);

  protected readonly Outcome = TicketScanOutcome;
  private readonly maxHistory = 20;

  @ViewChild('video', { static: true }) videoRef!: ElementRef<HTMLVideoElement>;

  events: ScanEventDto[] = [];
  loadingEvents = true;
  loadError: string | null = null;

  readonly eventControl = new FormControl<number | null>(null);
  readonly codeControl = new FormControl('', { nonNullable: true });

  /** the last answer of the server (null = nothing scanned yet) */
  result: ValidateTicketResultDto | null = null;
  history: ScanHistoryItem[] = [];
  busy = false;
  cameraOn = false;

  private stream: MediaStream | null = null;
  private frameRequest = 0;
  private lastDecodeAt = 0;
  /** the camera sees the same QR code many times in a second: the same code is sent again only after a pause */
  private lastCode = '';
  private lastCodeAt = 0;
  private readonly canvas = document.createElement('canvas');

  ngOnInit(): void {
    this.loadEvents();
  }

  ngOnDestroy(): void {
    this.stopCamera();
  }

  loadEvents(): void {
    this.loadingEvents = true;
    this.loadError = null;

    this.api
      .events()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (events) => {
          this.events = events;
          // the only event is chosen automatically
          if (events.length === 1) {
            this.eventControl.setValue(events[0].id);
          }
          this.loadingEvents = false;
        },
        error: (err) => {
          this.loadError = getErrorMessage(err);
          this.loadingEvents = false;
        }
      });
  }

  /** The button "Check" and the Enter key in the code field. */
  submitTyped(): void {
    this.submit(this.codeControl.value);
  }

  async startCamera(): Promise<void> {
    if (this.cameraOn) {
      return;
    }

    try {
      this.stream = await navigator.mediaDevices.getUserMedia({ video: { facingMode: 'environment' } });
      const video = this.videoRef.nativeElement;
      video.srcObject = this.stream;
      await video.play();
      this.cameraOn = true;
      // the frames are read outside of Angular, so every frame does not trigger a change detection
      this.zone.runOutsideAngular(() => this.readFrame());
    } catch {
      this.stopCamera();
      this.toaster.error(this.translate.instant('SCANNER.CAMERA_ERROR'));
    }
  }

  stopCamera(): void {
    cancelAnimationFrame(this.frameRequest);
    this.stream?.getTracks().forEach((track) => track.stop());
    this.stream = null;
    this.cameraOn = false;
  }

  private readFrame = (): void => {
    if (!this.cameraOn) {
      return;
    }

    const video = this.videoRef.nativeElement;
    const now = Date.now();

    // about 5 decodings per second are enough
    if (now - this.lastDecodeAt >= 200 && video.readyState === video.HAVE_ENOUGH_DATA && video.videoWidth > 0) {
      this.lastDecodeAt = now;
      this.canvas.width = video.videoWidth;
      this.canvas.height = video.videoHeight;
      const context = this.canvas.getContext('2d', { willReadFrequently: true });

      if (context) {
        context.drawImage(video, 0, 0, this.canvas.width, this.canvas.height);
        const image = context.getImageData(0, 0, this.canvas.width, this.canvas.height);
        const qr = jsQR(image.data, image.width, image.height);

        if (qr?.data) {
          const code = qr.data.trim();
          if (code !== this.lastCode || now - this.lastCodeAt > 3000) {
            this.lastCode = code;
            this.lastCodeAt = now;
            this.zone.run(() => this.submit(code));
          }
        }
      }
    }

    this.frameRequest = requestAnimationFrame(this.readFrame);
  };

  private submit(rawCode: string): void {
    const code = rawCode.trim();
    const eventId = this.eventControl.value;

    if (!code || eventId === null || this.busy) {
      return;
    }

    this.busy = true;

    this.api
      .validate({ code, eventId })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.result = result;
          this.history.unshift({
            at: new Date(),
            outcome: result.outcome,
            shortCode: code.substring(0, 8),
            seat: this.seatText(result)
          });
          this.history = this.history.slice(0, this.maxHistory);
          this.codeControl.reset('');
          this.busy = false;
        },
        error: (err) => {
          this.toaster.error(getErrorMessage(err));
          this.busy = false;
        }
      });
  }

  private seatText(result: ValidateTicketResultDto): string {
    if (!result.sectorName) {
      return '';
    }
    return `${result.sectorName}, ${result.rowLabel}-${result.number}`;
  }
}