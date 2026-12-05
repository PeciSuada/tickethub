/**
 * Response for GET /Settings (Admin)
 * Corresponds to: GetAppSettingsQueryDto.cs
 */
export interface GetAppSettingsQueryDto {
  /** how long the seats stay reserved while the buyer has not paid */
  reservationDurationMinutes: number;
  /** a refund is possible until this many days before the event */
  refundDeadlineDays: number;
  maxSeatsPerReservation: number;
  /** read only */
  baseCurrency: string;
}

/**
 * Command for PUT /Settings (Admin)
 * Corresponds to: UpdateAppSettingsCommand.cs
 */
export interface UpdateAppSettingsCommand {
  reservationDurationMinutes: number;
  refundDeadlineDays: number;
  maxSeatsPerReservation: number;
}