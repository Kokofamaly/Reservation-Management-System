import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useOptimistic } from 'react';
import { apiFetch } from '../api/client';
import { useToast } from '../components/Toast';
import type { RoomResponseDto } from '../types/room';
import type { BookingResponseDto, CreateBookingDto } from '../types/booking';
import type { BookingStatus } from '../types/enums';

function fetchRoom(id: number) {
  return apiFetch<{ roomDto: RoomResponseDto; bookingsForRoom: BookingResponseDto[] }>(`/rooms/${id}`, { method: 'GET' });
}

export function useRoomDetail(roomId: number | null) {
  const queryClient = useQueryClient();
  const { addToast } = useToast();

  const { data: roomDetail, isLoading: detailLoading, error: detailError } = useQuery({
    queryKey: ['room', roomId],
    queryFn: () => (roomId ? fetchRoom(roomId) : null),
    enabled: !!roomId,
  });

  const [optimisticBookings, addOptimisticBooking] = useOptimistic(
    roomDetail?.bookingsForRoom ?? [],
    (current, update: BookingResponseDto) =>
      update.id === '-1' ? [...current, update] : current.map((b) => (b.id === update.id ? update : b))
  );

  const [statusOptimisticBookings, setStatusOptimisticBooking] = useOptimistic(
    roomDetail?.bookingsForRoom ?? [],
    (current, update: { id: string; status: BookingStatus }) =>
      current.map((b) => (b.id === update.id ? { ...b, status: update.status } : b))
  );

  const bookMutation = useMutation({
    mutationFn: ({ roomId, dto }: { roomId: number; dto: CreateBookingDto }) =>
      apiFetch(`/bookings/${roomId}`, {
        method: 'POST',
        body: JSON.stringify(dto),
      }),
    onMutate: ({ roomId, dto }) => {
      if (roomId == null || roomId !== (roomDetail?.roomDto.id ?? -1)) return;
      addOptimisticBooking({
        id: '-1',
        roomId,
        status: 'Pending',
        startAt: dto.startAt,
        endAt: dto.endAt,
        createdAt: new Date().toISOString(),
        confirmationDeadline: dto.endAt,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['room', roomId] });
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to book room';
      addToast(message);
    },
  });

  const confirmMutation = useMutation({
    mutationFn: (bookingId: string) =>
      apiFetch(`/bookings/${bookingId}/confirm`, { method: 'PATCH' }),
    onMutate: (bookingId) => {
      setStatusOptimisticBooking({ id: bookingId, status: 'Confirmed' });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['room', roomId] });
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
      setStatusOptimisticBooking({ id: bookingId, status: 'Canceled' });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['room', roomId] });
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to cancel booking';
      addToast(message);
    },
  });

  const handleBookSubmit = (
    startAt: string,
    endAt: string,
    onSuccess?: () => void
  ) => {
    if (!roomId || !startAt || !endAt) return;
    bookMutation.mutate({
      roomId,
      dto: { roomId, startAt: new Date(startAt).toISOString(), endAt: new Date(endAt).toISOString() },
    });
    if (onSuccess) onSuccess();
  };

  return {
    roomDetail,
    detailLoading,
    detailError,
    optimisticBookings: statusOptimisticBookings ?? optimisticBookings,
    bookMutation,
    confirmMutation,
    cancelMutation,
    handleBookSubmit,
  };
}
