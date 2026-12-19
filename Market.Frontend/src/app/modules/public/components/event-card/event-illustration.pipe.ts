import { Pipe, PipeTransform } from '@angular/core';
import { illustrationFor } from './event-scene';

/** {{ details.eventCategoryName | eventIllustration }} -> path of the category illustration */
@Pipe({ name: 'eventIllustration', standalone: false })
export class EventIllustrationPipe implements PipeTransform {
  transform(categoryName: string | null | undefined): string {
    return illustrationFor(categoryName);
  }
}