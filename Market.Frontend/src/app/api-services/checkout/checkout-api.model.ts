/**
 * Response of GET /TicketOrders/preview
 * Corresponds to: CheckoutPreviewDto.cs
 */
export interface CheckoutPreviewDto {
  reservationId: number;
  baseCurrency: string;
  /** sum of the seat prices in KM */
  subtotalBase: number;
  /** the applied promo code, null = none */
  promoCode: string | null;
  discountPercent: number;
  /** discount in KM */
  discountBase: number;
  /** subtotal minus discount, in KM */
  totalBase: number;
  /** currency of the payment */
  currency: string;
  /** amount to pay in that currency */
  amount: number;
  /** how many KM one unit of the currency is worth (1 for KM) */
  rateToBase: number;
  /** ISO moment (UTC): since when the rate is valid */
  rateDateUtc: string;
}

/**
 * Body of POST /TicketOrders/pay
 * Corresponds to: PayReservationCommand.cs
 */
export interface PayReservationCommand {
  reservationId: number;
  /** currency code, empty/null = KM */
  currency?: string | null;
  promoCode?: string | null;
  /** only passed to the payment provider, never stored */
  cardNumber: string;
  cardHolder: string;
  /** the amount shown on the screen; the server refuses the payment if the rate changed and the amount is different */
  expectedAmount?: number | null;
}

/**
 * Response of POST /TicketOrders/pay
 * Corresponds to: PaymentResultDto.cs
 */
export interface PaymentResultDto {
  orderId: number;
  referenceNumber: string;
  currency: string;
  amount: number;
  totalBase: number;
  rateToBase: number;
  paidAtUtc: string;
}