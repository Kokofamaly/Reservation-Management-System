import { useState } from 'react';
import { useBookings } from '../hooks/useBookings';
import { BookingCard } from '../components/BookingCard';
import { BookingFilters } from '../components/BookingFilters';
import { STATUS_ORDER } from '../lib/statusOrder';
import { getBookingStatusLabel } from '../types/enums';
import './BookingsPage.css';

export function BookingsPage() {
  const [searchTerm, setSearchTerm] = useState('');
  const [dateFrom, setDateFrom] = useState<string>('');
  const [dateTo, setDateTo] = useState<string>('');
  const {
    bookings,
    isLoading,
    error,
    confirmMutation,
    cancelMutation,
  } = useBookings();

  if (isLoading) return <div>Loading bookings...</div>;
  if (error) return <div>Error loading bookings</div>;

  // Filter: search by roomId and date range
  const filteredBookings = bookings.filter((b) => {
    const matchSearch = searchTerm === '' || b.roomId.toString().includes(searchTerm);
    const matchFrom = dateFrom === '' || new Date(b.startAt) >= new Date(dateFrom);
    const matchTo = dateTo === '' || new Date(b.endAt) <= new Date(dateTo);
    return matchSearch && matchFrom && matchTo;
  });

  // Sort: Pending, Confirme, Expired, Canceled
  const sortedBookings = [...filteredBookings].sort(
    (a, b) =>
      STATUS_ORDER[getBookingStatusLabel(a.status)] -
      STATUS_ORDER[getBookingStatusLabel(b.status)]
  );

  const handleClear = () => {
    setSearchTerm('');
    setDateFrom('');
    setDateTo('');
  };

  return (
    <div className="bookings-page">
      <h1>Bookings</h1>

      <BookingFilters
        searchTerm={searchTerm}
        setSearchTerm={setSearchTerm}
        dateFrom={dateFrom}
        setDateFrom={setDateFrom}
        dateTo={dateTo}
        setDateTo={setDateTo}
        onClear={handleClear}
      />

      <ul className="booking-list">
        {sortedBookings.map((booking) => (
          <BookingCard
            key={booking.id}
            booking={booking}
            onConfirm={(id) => confirmMutation.mutate(id)}
            onCancel={(id) => cancelMutation.mutate(id)}
            isConfirming={confirmMutation.isPending}
            isCanceling={cancelMutation.isPending}
            showActions
          />
        ))}
      </ul>
    </div>
  );
}
