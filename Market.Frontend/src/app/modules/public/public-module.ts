import {NgModule} from '@angular/core';

import {PublicRoutingModule} from './public-routing-module';
import {PublicLayoutComponent} from './public-layout/public-layout.component';
import {LandingComponent} from './landing/landing.component';
import {SharedModule} from '../shared/shared-module';
import {ConverterComponent} from './converter/converter.component';
import {PublicEventsComponent} from './public-events/public-events.component';
import {PublicEventDetailsComponent} from './public-event-details/public-event-details.component';
import {EventCardComponent} from './components/event-card/event-card.component';
import {EventIllustrationPipe} from './components/event-card/event-illustration.pipe';


@NgModule({
  declarations: [
    PublicLayoutComponent,
    LandingComponent,
    ConverterComponent,
    PublicEventsComponent,
    PublicEventDetailsComponent,
    // parts of pages
    EventCardComponent,
    EventIllustrationPipe
  ],
  imports: [
    SharedModule,
    PublicRoutingModule,
  ]
})
export class PublicModule { }
