import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useState, useEffect, useOptimistic } from 'react';
import { apiFetch } from '../api/client';
import type { RoomResponseDto } from '../types/room';
import type { BookingResponseDto, CreateBookingDto } from '../types/booking';
import { getBookingStatusLabel } from '../types/enums';
import { formatDateTime } from '../lib/date';
import { useToast } from '../components/Toast';
import './RoomsPage.css';

function fetchRooms() {
  return apiFetch<RoomResponseDto[]>('/rooms', { method: 'GET' });
}

interface RoomDetail {
  roomDto: RoomResponseDto;
  bookingsForRoom: BookingResponseDto[];
}

function fetchRoom(id: number) {
  return apiFetch<RoomDetail>(`/rooms/${id}`, { method: 'GET' });
}

export function RoomsPage() {
  const queryClient = useQueryClient();
  const [selectedRoomId, setSelectedRoomId] = useState<number | null>(null);
  const [bookingRoomId, setBookingRoomId] = useState<number | null>(null);
  const [startAt, setStartAt] = useState<string>('');
  const [endAt, setEndAt] = useState<string>('');
  const { addToast } = useToast();

  const { data: rooms, isLoading, error } = useQuery({
    queryKey: ['rooms'],
    queryFn: fetchRooms,
  });

  const { data: roomDetail, isLoading: detailLoading, error: detailError } = useQuery({
    queryKey: ['room', selectedRoomId],
    queryFn: () => (selectedRoomId ? fetchRoom(selectedRoomId) : null),
    enabled: !!selectedRoomId,
  });

  const [optimisticBookings, addOptimisticBooking] = useOptimistic(
    roomDetail?.bookingsForRoom ?? [],
    (current, update: BookingResponseDto) =>
      update.id === '-1' ? [...current, update] : current.map((b) => (b.id === update.id ? update : b))
  );

  useEffect(() => {
    if (error) {
      addToast(error instanceof Error ? error.message : 'Failed to load rooms');
    }
  }, [error, addToast]);

  useEffect(() => {
    if (detailError) {
      addToast(detailError instanceof Error ? detailError.message : 'Failed to load room details');
    }
  }, [detailError, addToast]);

  const bookMutation = useMutation({
    mutationFn: ({ roomId, dto }: { roomId: number; dto: CreateBookingDto }) =>
      apiFetch(`/bookings/${roomId}`, {
        method: 'POST',
        body: JSON.stringify(dto),
      }),
    onMutate: ({ roomId, dto }) => {
      if (selectedRoomId == null || selectedRoomId !== roomId) return;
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
      queryClient.invalidateQueries({ queryKey: ['room', selectedRoomId] });
      setBookingRoomId(null);
      setStartAt('');
      setEndAt('');
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to book room';
      addToast(message);
    },
  });

  const handleBookSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!bookingRoomId || !startAt || !endAt) return;
    bookMutation.mutate({
      roomId: bookingRoomId,
      dto: { roomId: bookingRoomId, startAt: new Date(startAt).toISOString(), endAt: new Date(endAt).toISOString() },
    });
  };

  if (isLoading) return <div>Loading rooms...</div>;

  return (
    <div className="rooms-page">
      {selectedRoomId && roomDetail ? (
        <div className="room-detail">
          <h2>{roomDetail.roomDto.name}</h2>
          <p>Capacity: {roomDetail.roomDto.capacity}</p>
          <p>Location: {roomDetail.roomDto.location}</p>
          <p>Active: {roomDetail.roomDto.isActive ? 'Yes' : 'No'}</p>
          <h3>Bookings</h3>
          <ul className="booking-list">
            {optimisticBookings.map((booking) => (
              <li key={booking.id} className="booking-item">
                {getBookingStatusLabel(booking.status)} ({formatDateTime(booking.startAt)} to {formatDateTime(booking.endAt)})
              </li>
            ))}
          </ul>
          <div className="room-actions">
            <button className="btn-secondary" onClick={() => setSelectedRoomId(null)}>
              Back
            </button>
            <button className="btn-primary" onClick={() => setBookingRoomId(selectedRoomId)}>
              Book this room
            </button>
          </div>
        </div>
      ) : (
        <div className="room-list">
          {selectedRoomId && detailLoading && <div>Loading room details...</div>}
          {selectedRoomId && detailError && <div>Error loading room details</div>}
          {!selectedRoomId && (
            <>
              <h1>Rooms</h1>
              <ul className="room-list-items">
                {rooms?.map((room) => (
                  <li key={room.id} className="room-item clickable" onClick={() => setSelectedRoomId(room.id)}>
                    {room.name} - {room.capacity} capacity ({room.location})
                  </li>
                ))}
              </ul>
            </>
          )}
        </div>
      )}

      {bookingRoomId && (
        <div className="booking-form-card">
          <h3>Book Room</h3>
          <form onSubmit={handleBookSubmit} className="booking-form">
            <label className="form-label">
              Start time
              <input
                type="datetime-local"
                value={startAt}
                onChange={(e) => setStartAt(e.target.value)}
                required
              />
            </label>
            <label className="form-label">
              End time
              <input
                type="datetime-local"
                value={endAt}
                onChange={(e) => setEndAt(e.target.value)}
                required
              />
            </label>
            <div className="form-actions">
              <button type="submit" className="btn-primary" disabled={bookMutation.isPending}>
                {bookMutation.isPending ? 'Booking...' : 'Book'}
              </button>
              <button type="button" className="btn-secondary" onClick={() => setBookingRoomId(null)}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
}
