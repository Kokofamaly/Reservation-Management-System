import { useQuery, useMutation } from '@tanstack/react-query';
import { useState, useEffect } from 'react';
import { apiFetch } from '../api/client';
import type { RoomResponseDto } from '../types/room';
import type { BookingResponseDto, CreateBookingDto } from '../types/booking';
import { getBookingStatusLabel } from '../types/enums';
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
  const [selectedRoomId, setSelectedRoomId] = useState<number | null>(null);
  const [bookingRoomId, setBookingRoomId] = useState<number | null>(null);
  const [startAt, setStartAt] = useState<string>('');
  const [endAt, setEndAt] = useState<string>('');
  const { addToast } = useToast();

  const { data: rooms, isLoading, error } = useQuery({
    queryKey: ['rooms'],
    queryFn: fetchRooms,
  });

  const bookMutation = useMutation({
    mutationFn: ({ roomId, dto }: { roomId: number; dto: CreateBookingDto }) =>
      apiFetch(`/bookings/${roomId}`, {
        method: 'POST',
        body: JSON.stringify(dto),
      }),
    onSuccess: () => {
      setBookingRoomId(null);
      setStartAt('');
      setEndAt('');
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to book room';
      addToast(message);
    },
  });

  useEffect(() => {
    if (error) {
      addToast(error instanceof Error ? error.message : 'Failed to load rooms');
    }
  }, [error, addToast]);

  const { data: roomDetail, isLoading: detailLoading, error: detailError } = useQuery({
    queryKey: ['room', selectedRoomId],
    queryFn: () => (selectedRoomId ? fetchRoom(selectedRoomId) : null),
    enabled: !!selectedRoomId,
  });

  useEffect(() => {
    if (detailError) {
      addToast(detailError instanceof Error ? detailError.message : 'Failed to load room details');
    }
  }, [detailError, addToast]);

  const handleBookSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!bookingRoomId || !startAt || !endAt) return;
    bookMutation.mutate({
      roomId: bookingRoomId,
      dto: { roomId: bookingRoomId, 
        startAt: new Date(startAt).toISOString(), 
        endAt: new Date(endAt).toISOString() 
    },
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
            {roomDetail.bookingsForRoom.map((booking) => (
              <li key={booking.id} className="booking-item">
                {booking.startAt} to {booking.endAt})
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
