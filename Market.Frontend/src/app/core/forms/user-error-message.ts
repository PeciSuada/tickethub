import { HttpErrorResponse } from '@angular/common/http';
import { TranslateService } from '@ngx-translate/core';
import { getErrorMessage } from '../interceptors/error-logging-interceptor.service';

/**
 * The text of an error card in the user's language.
 * 403 (the role is not allowed to see the page) is translated here; other errors keep the server message.
 */
export function userErrorMessage(error: HttpErrorResponse, translate: TranslateService): string {
  if ((error as HttpErrorResponse | null)?.status === 403) {
    return translate.instant('ERRORS.FORBIDDEN');
  }
  return getErrorMessage(error);
}