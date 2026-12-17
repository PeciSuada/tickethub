import {NgModule} from '@angular/core';

import {ClientRoutingModule} from './client-routing-module';
import {SharedModule} from '../shared/shared-module';
import {ClientLayoutComponent} from './client-layout/client-layout.component';
import {ClientHomeComponent} from './client-home/client-home.component';
import {ClientOrdersComponent} from './client-orders/client-orders.component';
import {ClientReservationsComponent} from './client-reservations/client-reservations.component';
import {PromoCodesComponent} from './promo-codes/promo-codes.component';
import {MyTicketsComponent} from './my-tickets/my-tickets.component';
import {SalesReportComponent} from './sales-report/sales-report.component';
import {DashboardComponent} from './dashboard/dashboard.component';
import {ScannerComponent} from './scanner/scanner.component';
import {TicketCardComponent} from './ticket-card/ticket-card.component';
import {CheckoutComponent} from './checkout/checkout.component';
import {ClientOrderDetailsComponent} from './client-order-details/client-order-details.component';
import {OrganizerProfileComponent} from './organizer-profile/organizer-profile.component';
import {MyEventsComponent} from './my-events/my-events.component';
import {EventUpsertComponent} from './my-events/event-upsert/event-upsert.component';
import {EventImageComponent} from './my-events/event-image/event-image.component';
import {EventPricesComponent} from './my-events/event-prices/event-prices.component';
import {AccountModule} from '../account/account-module';


@NgModule({
  declarations: [
    MyTicketsComponent,
    SalesReportComponent,
    DashboardComponent,
    ScannerComponent,
    TicketCardComponent,
    CheckoutComponent,
    PromoCodesComponent,
    ClientReservationsComponent,
    ClientLayoutComponent,
    ClientHomeComponent,
    ClientOrdersComponent,
    ClientOrderDetailsComponent,
    OrganizerProfileComponent,
    MyEventsComponent,
    EventUpsertComponent,
    EventImageComponent,
    EventPricesComponent
  ],
  imports: [
    SharedModule,
    ClientRoutingModule,
    // "Moj profil" (/client/profile) – ista stranica kao /admin/profile
    AccountModule
  ]
})
export class ClientModule { }
