import { useState } from 'react';
import { useParams, useNavigate } from 'react-router';
import { ApiError } from '../api/client';
import { BookingForm } from '../components/BookingForm';
import { BookingCard } from '../components/BookingCard';
import { useRoomDetail } from '../hooks/useRoomDetail';
import './RoomsPage.css';

export function RoomPage() {
  const { roomId: roomIdParam } = useParams<{ roomId: string }>();
  const navigate = useNavigate();
  const [bookingRoomId, setBookingRoomId] = useState<number | null>(null);
  const [bookingsOpen, setBookingsOpen] = useState(false);

  const roomId = roomIdParam ? parseInt(roomIdParam, 10) : null;
  const { roomDetail, detailLoading, detailError, optimisticBookings, bookMutation, handleBookSubmit } = useRoomDetail(roomId);

  if (detailLoading) return <div>Loading room details...</div>;
  if (detailError instanceof ApiError && detailError.status === 404) {
    return <div>Room not found</div>;
  }
  if (detailError) return <div>Error loading room details</div>;
  if (!roomDetail) return <div>Room not found</div>;

  const handleGoBack = () => {
    navigate('/rooms');
  };

  return (
    <div className="room-detail">
      <div className="room-header">
        <div className="room-header-actions">
          <button className="btn btn-secondary" onClick={handleGoBack}>
            Back
          </button>
          <button className="btn btn-primary" onClick={() => setBookingRoomId(roomId)} disabled={!roomDetail.roomDto.isActive}>
            Book this room
          </button>
        </div>
        <h2>{roomDetail.roomDto.name}</h2>
      </div>
      <p>Capacity: {roomDetail.roomDto.capacity}</p>
      <p>Location: {roomDetail.roomDto.location}</p>
      <p>Active: {roomDetail.roomDto.isActive ? 'Yes' : 'No'}</p>
      <div className="bookings-header">
        <button
          className="btn btn-secondary btn-sm"
          onClick={() => setBookingsOpen(!bookingsOpen)}
        >
          {bookingsOpen ? 'Hide bookings for this room' : 'Show bookings for this room'}
        </button>
      </div>
      {bookingsOpen && (
        <ul className="booking-list">
          {optimisticBookings.map((booking) => (
            <BookingCard
              key={booking.id}
              booking={booking}
              showActions={false}
              showRoomLink={false}
            />
          ))}
        </ul>
      )}
      {bookingRoomId && (
        <div className="booking-form-card">
          <h3>Book Room</h3>
          <BookingForm
            onSubmit={(startAt, endAt) => handleBookSubmit(startAt, endAt, () => setBookingRoomId(null))}
            onCancel={() => setBookingRoomId(null)}
            isPending={bookMutation.isPending}
          />
        </div>
      )}
    </div>
  );
}
