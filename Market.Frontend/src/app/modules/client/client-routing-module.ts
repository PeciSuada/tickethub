import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ClientLayoutComponent } from './client-layout/client-layout.component';
import { ClientHomeComponent } from './client-home/client-home.component';
import { ClientOrdersComponent } from './client-orders/client-orders.component';
import { ClientReservationsComponent } from './client-reservations/client-reservations.component';
import { PromoCodesComponent } from './promo-codes/promo-codes.component';
import { MyTicketsComponent } from './my-tickets/my-tickets.component';
import { SalesReportComponent } from './sales-report/sales-report.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { ScannerComponent } from './scanner/scanner.component';
import { CheckoutComponent } from './checkout/checkout.component';
import { ClientOrderDetailsComponent } from './client-order-details/client-order-details.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { OrganizerProfileComponent } from './organizer-profile/organizer-profile.component';
import { MyEventsComponent } from './my-events/my-events.component';
import { EventUpsertComponent } from './my-events/event-upsert/event-upsert.component';
import { EventPricesComponent } from './my-events/event-prices/event-prices.component';
import { myAuthData, myAuthGuard } from '../../core/guards/my-auth-guard';

// Rute ispod /client (guard u app-routing-module.ts: bilo koji prijavljeni korisnik)
const routes: Routes = [
  {
    path: '',
    component: ClientLayoutComponent,
    children: [
      { path: 'tickets', component: MyTicketsComponent },
      { path: 'checkout/:reservationId', component: CheckoutComponent },
      // promo codes: admin and organizer (no role guard here, the backend enforces the AdminOrOrganizer policy and the owner)
      { path: 'promo-codes', component: PromoCodesComponent },
      { path: 'reservations', component: ClientReservationsComponent },
      // dashboard: admin and organizer (no role guard here, the backend enforces the AdminOrOrganizer policy and the owner)
      { path: 'dashboard', component: DashboardComponent },
      // sales report: admin and organizer (no role guard here, the backend enforces the AdminOrOrganizer policy and the owner)
      { path: 'sales-report', component: SalesReportComponent },
      // entrance control: only the Scanner role (the backend enforces the Scanner policy on the endpoints)
      { path: 'scanner', component: ScannerComponent, canActivate: [myAuthGuard], data: myAuthData({ requireScanner: true }) },
      // default → /client
      { path: '', component: ClientHomeComponent, pathMatch: 'full' },
      { path: 'orders', component: ClientOrdersComponent },
      { path: 'orders/:id', component: ClientOrderDetailsComponent },
      // ista stranica kao /admin/profile (deklarisana u AccountModule)
      { path: 'profile', component: MyProfileComponent },
      // own organizer profile: the guard stands on this child route, the backend enforces the Organizer policy
      { path: 'organizer-profile', component: OrganizerProfileComponent, canActivate: [myAuthGuard], data: myAuthData({ requireOrganizer: true }) },
      // own events (organizer only): the guard stands on each child route, the backend enforces the Organizer policy and the owner
      { path: 'my-events', component: MyEventsComponent, canActivate: [myAuthGuard], data: myAuthData({ requireOrganizer: true }) },
      { path: 'my-events/add', component: EventUpsertComponent, canActivate: [myAuthGuard], data: myAuthData({ requireOrganizer: true }) },
      { path: 'my-events/:id/edit', component: EventUpsertComponent, canActivate: [myAuthGuard], data: myAuthData({ requireOrganizer: true }) },
      { path: 'my-events/:id/prices', component: EventPricesComponent, canActivate: [myAuthGuard], data: myAuthData({ requireOrganizer: true }) },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ClientRoutingModule { }
