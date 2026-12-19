# TicketHub

Web application for selling event tickets. Built for the course Razvoj softvera I (RS1) 2026/27 on the RS1 starter
(ASP.NET Core, Clean Architecture, CQRS, Angular).

Organizers publish events with sectors, seats and a price list per seat category. Buyers browse events, pick exact seats
on the venue plan, pay in KM or EUR and get a ticket with a QR code. Scanners validate tickets at the entrance.

## Contents

- [Roles and demo accounts](#roles-and-demo-accounts)
- [Features](#features)
- [Buyer flow](#buyer-flow)
- [Architecture](#architecture)
- [Data model](#data-model)
- [Payment and currencies](#payment-and-currencies)
- [Running locally](#running-locally)
- [Configuration and secrets](#configuration-and-secrets)
- [Database backup](#database-backup)
- [Tests](#tests)
- [Project organization](#project-organization)

## Roles and demo accounts

The seeders create one account for every role and demo events (development data).

| Role | E-mail | Password | What the role can do |
|------|--------|----------|----------------------|
| Admin | admin@market.local | Admin123! | catalogs (cities, venues, sectors, seats, categories), all events, orders and refunds, exchange rates, settings, dashboard |
| Organizer | organizer@market.local | Organizer123! | own events, price lists, promo codes, sales report with CSV export, dashboard |
| Scanner | scanner@market.local | Scanner123! | validates tickets at the entrance (QR scanner screen) |
| Buyer | register on /auth/register | own password | browses events, reserves seats, pays, tickets, refunds |

## Features

- public event list with search, filters (category, city, dates) and paging; the filters live in the address
- event page with a data-driven seat map: the colour of a seat comes from its seat category
- reservation of up to N seats with an expiry timer (a background job releases expired reservations)
- checkout with a currency choice (KM or EUR), promo codes and a card payment (test card numbers)
- tickets with a QR code, validated at the entrance by the scanner (a ticket works only once)
- cancel and refund in the same currency and at the same rate as the payment
- promo codes (percentage discount, validity period, usage limit, per event or per organizer)
- dashboard (sales, occupancy, entered, revenue) and sales report per event with CSV export
- settings screen (reservation duration, maximum seats, refund deadline), changed in the database, not in the code
- admin catalogs, organizer profile, forgot and reset password by e-mail
- Bosnian and English translations (ngx-translate)

## Buyer flow

```mermaid
sequenceDiagram
    actor B as Buyer
    participant W as Angular app
    participant A as API
    participant D as Database
    actor S as Scanner
    B->>W: browse events (search, filters)
    W->>A: GET public events
    B->>W: choose seats on the seat map
    W->>A: POST reservation (seat ids)
    A->>D: hold seats, expires after N minutes
    B->>W: checkout (currency, promo code)
    W->>A: POST checkout/preview
    A-->>W: price in KM and in the chosen currency
    B->>W: pay with a card
    W->>A: POST checkout/pay
    A->>D: order, payment, order seats, tickets (one transaction)
    A-->>W: tickets with QR codes
    S->>A: POST ticket scan (code from QR)
    A->>D: ticket Valid to Used
    B->>W: cancel an order
    W->>A: POST refund
    A->>D: payment Refunded, tickets Cancelled, seats free again
```

If the buyer does not pay in time, the reservation expires and the seats are free again.

## Architecture

```
Market.Backend
  Market.API              controllers, middleware, filters, Program.cs
  Market.Application      CQRS: commands, queries, handlers, FluentValidation validators, DTOs (per module)
  Market.Domain           entities and enums, constraints of the fields
  Market.Infrastructure   EF Core (Fluent API configurations, migrations, seeders), payments, e-mail, background jobs
  Market.Shared           constants, shared DTOs, options
  Market.Tests            unit and integration tests
Market.Frontend           Angular 21 + Angular Material, lazy loaded modules: public, client, admin, auth
dokumenti                 class diagram, research of existing ticket sites (screenshots)
db-backups                zip archive of the database
```

- Controllers only call MediatR; the logic is in the handlers (Application layer).
- Every command is validated by a FluentValidation validator before the handler runs.
- Entities are never sent to the client: DTOs are used.
- The database configuration is written with the EF Core Fluent API (unique indexes guarantee that one seat of one event
  can be held or sold only once).
- Lists use paging and filters on the server.

## Data model

Class diagram of the whole domain: [dokumenti/class-diagram.png](dokumenti/class-diagram.png).
The core of the ticket sale:

```mermaid
erDiagram
    CITY ||--o{ VENUE : "has"
    VENUE ||--o{ SECTOR : "has"
    SECTOR ||--o{ SEAT : "has"
    SEAT_CATEGORY ||--o{ SEAT : "classifies"
    MARKET_USER ||--o| ORGANIZER : "has profile"
    ORGANIZER ||--o{ EVENT : "owns"
    EVENT_CATEGORY ||--o{ EVENT : "groups"
    VENUE ||--o{ EVENT : "hosts"
    EVENT ||--o{ EVENT_PRICE : "price list"
    SEAT_CATEGORY ||--o{ EVENT_PRICE : "is priced"
    MARKET_USER ||--o{ RESERVATION : "holds"
    EVENT ||--o{ RESERVATION : "for"
    RESERVATION ||--o{ RESERVATION_SEAT : "holds seats"
    SEAT ||--o{ RESERVATION_SEAT : "is held"
    RESERVATION ||--o| ORDER : "is paid by"
    MARKET_USER ||--o{ ORDER : "places"
    EVENT ||--o{ ORDER : "for"
    PROMO_CODE ||--o{ ORDER : "discounts"
    ORGANIZER ||--o{ PROMO_CODE : "owns"
    ORDER ||--o{ ORDER_SEAT : "sold seats"
    SEAT ||--o{ ORDER_SEAT : "is sold"
    ORDER ||--o{ PAYMENT : "paid with"
    ORDER_SEAT ||--|| TICKET : "proof"
    CURRENCY ||--o{ EXCHANGE_RATE : "rate history"
    MARKET_USER ||--o{ REFRESH_TOKEN : "sessions"
    MARKET_USER ||--o{ PASSWORD_RESET_TOKEN : "reset links"
```

Other tables: `AppSetting` (key and value settings edited by the admin).
The template leftovers (product, product category, promotion, order item) still exist in the database and are not used by the ticket flow.

## Payment and currencies

- Prices are stored in KM (base currency). The buyer can pay in KM or EUR; a converter shows the amount before paying.
- The payment stores the currency, the amount, the exchange rate and the date of the rate. The values are copied and never
  recalculated, so an old payment keeps its amount when the rates change.
- A refund uses the stored values of the payment (same currency, same rate).
- Exchange rates are never edited: a new rate with a valid-from date is added (1 EUR = 1.95583 KM is the fixed rate of the
  Central Bank of Bosnia and Herzegovina).
- The card payment is a test gateway: `4242 4242 4242 4242` pays, `4000 0000 0000 0002` is declined. Only the last four digits are stored.

## Running locally

Needed: .NET 10 SDK, Node.js with npm, SQL Server (the default connection string expects `localhost,1433`).

1. Database: restore the backup from [db-backups](db-backups/README.md), or let the application create it with the migrations
   (`dotnet ef database update --project Market.Infrastructure --startup-project Market.API` from `Market.Backend`).
2. Backend, from `Market.Backend`:
   `dotnet run --project Market.API --launch-profile https` (https://localhost:7100, Swagger at /swagger)
3. Frontend, from `Market.Frontend`: `npm install`, then `npm start` (http://localhost:4200)

## Configuration and secrets

- Settings that are not secret are in files: `appsettings.json`, `appsettings.Development.json`, `appsettings.Testing.json`
  (logging, CORS, token lifetime, reservation job, exchange rate provider).
- Secrets are not committed. The values in `appsettings.json` are only local defaults and are replaced with
  [user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets):

```
cd Market.Backend
dotnet user-secrets set "ConnectionStrings:Main" "Server=localhost,1433;Database=Market2026;User ID=sa;Password=<password>;TrustServerCertificate=True" --project Market.API
dotnet user-secrets set "Email:Smtp:Password" "<smtp password>" --project Market.API
```

- The e-mail settings (`Email:Smtp`) are empty by default; without them the "forgot password" mail is not sent.
- `Jwt:Key` (token signing key) is checked at start-up (`JwtKeyGuard`); outside development use a long random value from user-secrets or an environment variable.
- Environments: `Development` (profile `https`) and `Testing` (profile `https-testing`, database `Market2026_Testing`, `npm run start:testing`).

## Database backup

A full backup of the database (with the demo data) is in [db-backups](db-backups/) as a zip archive.
How to restore it: [db-backups/README.md](db-backups/README.md).

## Tests

```
cd Market.Backend
dotnet test
```

Unit tests (for example refund rules, reservation rules, currency converter, exchange rate refresh, configuration guards)
and integration tests (accounts, catalog, orders) are in `Market.Tests`, grouped by module.

## Project organization

Work is tracked with GitHub issues and the public GitHub Project. Every feature is an issue; every issue has one branch
(`<number>-<name>`) and one pull request with `Closes #<number>`, a description and a review comment on the code.