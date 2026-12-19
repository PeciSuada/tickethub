import { Component, Input } from '@angular/core';
import { PublicEventListItemDto } from '../../../../api-services/events/public-events-api.model';
import { EventScene, illustrationFor, sceneFor } from './event-scene';

/**
 * One event as a ticket-shaped card (used on the home page and in the event list).
 * The picture is the poster uploaded by the organizer; without a poster an illustration
 * is chosen from the category name (see event-scene.ts and public/illustrations/*.svg).
 */
@Component({
  selector: 'app-event-card',
  standalone: false,
  templateUrl: './event-card.component.html',
  styleUrl: './event-card.component.scss'
})
export class EventCardComponent {
  @Input({ required: true }) event!: PublicEventListItemDto;

  get scene(): EventScene {
    return sceneFor(this.event.eventCategoryName);
  }

  get illustration(): string {
    return illustrationFor(this.event.eventCategoryName);
  }
}