import type { BookingStatus } from '../types/enums';

export const STATUS_ORDER: Record<BookingStatus, number> = {
  Pending: 0,
  Confirmed: 1,
  Expired: 2,
  Canceled: 3,
};
