import type { BookingStatus } from '../types/enums';
import { getBookingStatusLabel } from '../types/enums';

interface StatusBadgeProps {
  status: BookingStatus | number | string;
}

export function StatusBadge({ status }: StatusBadgeProps) {
  const label = getBookingStatusLabel(status);
  return (
    <span className={`status-badge status-${label.toLowerCase()}`}>
      {label}
    </span>
  );
}
