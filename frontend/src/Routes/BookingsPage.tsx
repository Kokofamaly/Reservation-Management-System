import { useQuery, useMutation } from '@tanstack/react-query';
import { useEffect } from 'react';
import { apiFetch } from '../api/client';
import type { BookingResponseDto } from '../types/booking';
import { getBookingStatusLabel } from '../types/enums';
import { useToast } from '../components/Toast';
import './BookingsPage.css';

function fetchBookings() {
  return apiFetch<BookingResponseDto[]>('/bookings', { method: 'GET' });
}

export function BookingsPage() {
  const { data: bookings, isLoading, error } = useQuery({
    queryKey: ['bookings'],
    queryFn: fetchBookings,
  });

  const { addToast } = useToast();

  useEffect(() => {
    if (error) {
      addToast(error instanceof Error ? error.message : 'Failed to load bookings');
    }
  }, [error, addToast]);

  const confirmMutation = useMutation({
    mutationFn: (bookingId: string) =>
      apiFetch(`/bookings/${bookingId}/confirm`, { method: 'PATCH' }),
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to confirm booking';
      addToast(message);
    },
  });

  const cancelMutation = useMutation({
    mutationFn: (bookingId: string) =>
      apiFetch(`/bookings/${bookingId}/cancel`, { method: 'PATCH' }),
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to cancel booking';
      addToast(message);
    },
  });

  if (isLoading) return <div>Loading bookings...</div>;

  return (
    <div className="bookings-page">
      <h1>Bookings</h1>
      <ul className="booking-list">
        {bookings?.map((booking) => {
          const statusLabel = getBookingStatusLabel(booking.status);
          const isPending = statusLabel === 'Pending';
          const isConfirmed = statusLabel === 'Confirmed';
          return (
            <li key={booking.id} className="booking-item">
              Room {booking.roomId} - {statusLabel} ({booking.startAt} to {booking.endAt})
              {isPending && (
                <button
                  className="btn-sm btn-outline"
                  onClick={() => confirmMutation.mutate(booking.id)}
                  disabled={confirmMutation.isPending}
                >
                  Confirm
                </button>
              )}
              {(isPending || isConfirmed) && (
                <button
                  className="btn-sm btn-outline"
                  onClick={() => cancelMutation.mutate(booking.id)}
                  disabled={cancelMutation.isPending}
                >
                  Cancel
                </button>
              )}
            </li>
          );
        })}
      </ul>
    </div>
  );
}
