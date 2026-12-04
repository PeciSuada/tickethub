import {NgModule} from '@angular/core';

import {PublicRoutingModule} from './public-routing-module';
import {PublicLayoutComponent} from './public-layout/public-layout.component';
import {SearchProductsComponent} from './search-products/search-products.component';
import {LandingComponent} from './landing/landing.component';
import {SharedModule} from '../shared/shared-module';
import {ProductCardComponent} from './components/product-card/product-card.component';
import {PromotionsCarouselComponent} from './components/promotions-carousel/promotions-carousel.component';
import {ConverterComponent} from './converter/converter.component';
import {PublicEventsComponent} from './public-events/public-events.component';
import {PublicEventDetailsComponent} from './public-event-details/public-event-details.component';


@NgModule({
  declarations: [
    PublicLayoutComponent,
    LandingComponent,
    SearchProductsComponent,
    ConverterComponent,
    PublicEventsComponent,
    PublicEventDetailsComponent,
    // dijelovi stranica
    ProductCardComponent,
    PromotionsCarouselComponent
  ],
  imports: [
    SharedModule,
    PublicRoutingModule,
  ]
})
export class PublicModule { }
