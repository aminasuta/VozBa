/**
 * Response for GET /Settings
 * Corresponds to: GetAppSettingsQueryDto.cs
 */
export interface GetAppSettingsQueryDto {
  checkInOpensHoursBeforeDeparture: number;
  checkInClosesHoursBeforeDeparture: number;
  cancellationDeadlineHours: number;
  refundPercentage: number;
  maxTicketsPerPurchase: number;
  /** e.g. "BAM", "EUR" */
  defaultCurrencyCode: string;
}

/**
 * Command for PUT /Settings (Admin)
 * Corresponds to: UpdateAppSettingsCommand.cs
 */
export interface UpdateAppSettingsCommand {
  checkInOpensHoursBeforeDeparture: number;
  checkInClosesHoursBeforeDeparture: number;
  cancellationDeadlineHours: number;
  refundPercentage: number;
  maxTicketsPerPurchase: number;
  defaultCurrencyCode: string;
}
