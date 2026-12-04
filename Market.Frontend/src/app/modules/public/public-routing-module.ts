import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { PublicLayoutComponent } from './public-layout/public-layout.component';
import { LandingComponent } from './landing/landing.component';
import { SearchProductsComponent } from './search-products/search-products.component';
import { ConverterComponent } from './converter/converter.component';
import { PublicEventsComponent } from './public-events/public-events.component';
import { PublicEventDetailsComponent } from './public-event-details/public-event-details.component';

const routes: Routes = [
  {
    path: '',
    component: PublicLayoutComponent,
    // children se prikazuju u <router-outlet> unutar PublicLayoutComponent
    children: [
      {
        path: '',
        component: LandingComponent
      },
      {
        path: 'search',
        component: SearchProductsComponent
      },
      {
        // seedane promocije (prenesene iz V15) vode na /products?... → pretraga.
        // Query parametri ostaju (nepoznate pretraga ignoriše); nepoznate rute hvata '**' ispod.
        path: 'products',
        redirectTo: 'search'
      },
      {
        path: 'events',
        component: PublicEventsComponent
      },
      {
        path: 'events/:id',
        component: PublicEventDetailsComponent
      },
      {
        path: 'converter',
        component: ConverterComponent
      },
      // kasnije može i ovako:
      // { path: 'about', component: AboutComponent },
      // { path: 'contact', component: ContactComponent },

      { path: '**', redirectTo: '' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublicRoutingModule {}
