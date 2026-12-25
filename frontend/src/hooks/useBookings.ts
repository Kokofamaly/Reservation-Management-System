import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useOptimistic } from 'react';
import { apiFetch } from '../api/client';
import { useToast } from '../components/Toast';
import type { BookingResponseDto } from '../types/booking';
import type { BookingStatus } from '../types/enums';

function fetchBookings() {
  return apiFetch<BookingResponseDto[]>('/bookings', { method: 'GET' });
}

export function useBookings() {
  const queryClient = useQueryClient();
  const { addToast } = useToast();

  const { data: bookings, isLoading, error } = useQuery({
    queryKey: ['bookings'],
    queryFn: fetchBookings,
  });

  const [optimisticBookings, updateOptimisticBooking] = useOptimistic(
    bookings ?? [],
    (current, update: { id: string; status: BookingStatus }) =>
      current.map((b) => (b.id === update.id ? { ...b, status: update.status } : b))
  );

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

  return {
    bookings: optimisticBookings,
    isLoading,
    error,
    confirmMutation,
    cancelMutation,
  };
}
