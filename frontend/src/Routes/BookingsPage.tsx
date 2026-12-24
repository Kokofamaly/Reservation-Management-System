import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useEffect, useOptimistic } from 'react';
import { apiFetch } from '../api/client';
import type { BookingResponseDto } from '../types/booking';
import type { BookingStatus } from '../types/enums';
import { getBookingStatusLabel } from '../types/enums';
import { formatDateTime } from '../lib/date';
import { useToast } from '../components/Toast';
import './BookingsPage.css';

function fetchBookings() {
  return apiFetch<BookingResponseDto[]>('/bookings', { method: 'GET' });
}

export function BookingsPage() {
  const queryClient = useQueryClient();
  const { data: bookings, isLoading, error } = useQuery({
    queryKey: ['bookings'],
    queryFn: fetchBookings,
  });

  const { addToast } = useToast();

  const [optimisticBookings, updateOptimisticBooking] = useOptimistic(
    bookings ?? [],
    (current, update: { id: string; status: BookingStatus }) =>
      current.map((b) => (b.id === update.id ? { ...b, status: update.status } : b))
  );

  useEffect(() => {
    if (error) {
      addToast(error instanceof Error ? error.message : 'Failed to load bookings');
    }
  }, [error, addToast]);

  const confirmMutation = useMutation({
    mutationFn: (bookingId: string) =>
      apiFetch(`/bookings/${bookingId}/confirm`, { method: 'PATCH' }),
    onMutate: (bookingId) => {
      updateOptimisticBooking({ id: bookingId, status: 'Confirmed' });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to confirm booking';
      addToast(message);
    },
  });

  const cancelMutation = useMutation({
    mutationFn: (bookingId: string) =>
      apiFetch(`/bookings/${bookingId}/cancel`, { method: 'PATCH' }),
    onMutate: (bookingId) => {
      updateOptimisticBooking({ id: bookingId, status: 'Canceled' });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
    },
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
        {optimisticBookings.map((booking) => {
          const statusLabel = getBookingStatusLabel(booking.status);
          const isPending = statusLabel === 'Pending';
          const isConfirmed = statusLabel === 'Confirmed';
          return (
            <li key={booking.id} className="booking-item">
              Room {booking.roomId} - {statusLabel} ({formatDateTime(booking.startAt)} to {formatDateTime(booking.endAt)})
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
