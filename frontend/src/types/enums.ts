export const BookingStatus = {
  Pending: 'Pending',
  Confirmed: 'Confirmed',
  Canceled: 'Canceled',
  Expired: 'Expired',
} as const;

export type BookingStatus = typeof BookingStatus[keyof typeof BookingStatus];

export const bookingStatusLabels: Record<number, BookingStatus> = {
  0: BookingStatus.Pending,
  1: BookingStatus.Confirmed,
  2: BookingStatus.Canceled,
  3: BookingStatus.Expired,
};

export function getBookingStatusLabel(value: number | string): BookingStatus {
  if (typeof value === 'string') {
    return value as BookingStatus;
  }
  return bookingStatusLabels[value] ?? BookingStatus.Pending;
}
