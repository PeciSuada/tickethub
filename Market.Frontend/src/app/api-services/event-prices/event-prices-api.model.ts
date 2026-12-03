// === QUERIES (READ) ===

/**
 * Response item for GET /Events/{eventId}/prices
 * Corresponds to: EventPriceItemDto.cs
 */
export interface EventPriceItemDto {
  seatCategoryId: number;
  seatCategoryName: string;
  colorHex: string;
  /** number of seats of this category in the venue of the event */
  seatCount: number;
  /** price in KM, null while it is not set */
  price: number | null;
}

// === COMMANDS (WRITE) ===

/**
 * Command for PUT /Events/{eventId}/prices/{seatCategoryId}
 * Corresponds to: SetEventPriceCommand.cs
 */
export interface SetEventPriceCommand {
  price: number;
}