import { Link, useNavigate } from 'react-router';
import type { BookingResponseDto } from '../types/booking';
import { getBookingStatusLabel } from '../types/enums';
import { formatDateTime } from '../lib/date';
import { StatusBadge } from './StatusBadge';

interface BookingCardProps {
  booking: BookingResponseDto;
  onConfirm?: (id: string) => void;
  onCancel?: (id: string) => void;
  isConfirming?: boolean;
  isCanceling?: boolean;
  showActions?: boolean;
  showRoomLink?: boolean;
}

export function BookingCard({
  booking,
  onConfirm,
  onCancel,
  isConfirming,
  isCanceling,
  showActions = true,
  showRoomLink = true,
}: BookingCardProps) {
  const navigate = useNavigate();
  const statusLabel = getBookingStatusLabel(booking.status);
  const isPending = statusLabel === 'Pending';
  const isConfirmed = statusLabel === 'Confirmed';

  const handleGoToRoom = (roomId: number) => {
    navigate(`/rooms/${roomId}`);
  };

  return (
    <li className="booking-card">
      <div className="card-body">
        {showRoomLink && (
          <div className="card-field">
            <span className="card-label">Room:</span>
            <Link
              to={`/rooms/${booking.roomId}`}
              className="card-link"
            >
              #{booking.roomId}
            </Link>
          </div>
        )}
        <div className="card-field">
          <span className="card-label">Start At:</span>
          <span className="card-value">{formatDateTime(booking.startAt)}</span>
        </div>
        <div className="card-field">
          <span className="card-label">End At:</span>
          <span className="card-value">{formatDateTime(booking.endAt)}</span>
        </div>
        <div className="card-field card-status">
          <span className="card-label">Status:</span>
          <StatusBadge status={booking.status} />
        </div>
      </div>
      {showActions && (
        <div className="card-actions">
          {isPending && (
            <button
              className="btn btn-sm btn-outline"
              onClick={() => onConfirm?.(booking.id)}
              disabled={isConfirming}
            >
              Confirm
            </button>
          )}
          {(isPending || isConfirmed) && (
            <button
              className="btn btn-sm btn-outline"
              onClick={() => onCancel?.(booking.id)}
              disabled={isCanceling}
            >
              Cancel
            </button>
          )}
        </div>
      )}
    </li>
  );
}
