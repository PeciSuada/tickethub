/**
 * Body for POST /Reservations
 * Corresponds to: CreateReservationCommand.cs
 */
export interface CreateReservationCommand {
  eventId: number;
  seatIds: number[];
}

/**
 * Response of POST /Reservations and GET /Reservations/active
 * Corresponds to: ReservationDetailsDto.cs
 */
export interface ReservationDetailsDto {
  id: number;
  eventId: number;
  eventTitle: string;
  /** ISO moment (UTC): when the seats are released */
  expiresAtUtc: string;
  seats: ReservationSeatDto[];
  /** sum of the seat prices in KM */
  totalPrice: number;
}

export interface ReservationSeatDto {
  seatId: number;
  sectorName: string;
  rowLabel: string;
  number: number;
  /** price in KM at the moment of the reservation */
  price: number;
}

/**
 * Response of GET /Reservations/{id}/quote?currency=EUR
 * Corresponds to: ReservationQuoteDto.cs
 */
export interface ReservationQuoteDto {
  reservationId: number;
  baseCurrency: string;
  /** total in the base currency (KM) */
  totalBase: number;
  /** currency of the quote, e.g. EUR */
  currency: string;
  /** total in that currency, rounded to its decimal places */
  totalConverted: number;
  /** how many KM one unit of the currency is worth */
  currencyRateToBase: number;
  /** ISO moment (UTC): since when the applied rate is valid */
  rateDateUtc: string;
}