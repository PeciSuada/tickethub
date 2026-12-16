/**
 * Response of POST /TicketOrders/{orderId}/cancel
 * Corresponds to: RefundResultDto.cs
 */
export interface RefundResultDto {
  orderId: number;
  referenceNumber: string;
  /** currency of the payment (the money is returned in it) */
  currency: string;
  refundedAmount: number;
  /** the same amount in KM */
  refundedBase: number;
  /** the rate that was saved at the payment */
  rateToBase: number;
  refundedAtUtc: string;
}