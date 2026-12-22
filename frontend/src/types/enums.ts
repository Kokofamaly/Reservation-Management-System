export const BookingStatus = {
  Pending: 'Pending',
  Confirmed: 'Confirmed',
  Canceled: 'Canceled',
  Expired: 'Expired',
} as const;

export type BookingStatus = typeof BookingStatus[keyof typeof BookingStatus];
