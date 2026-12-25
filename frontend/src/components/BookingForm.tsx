import { useState } from 'react';

interface BookingFormProps {
  onSubmit: (startAt: string, endAt: string) => void;
  onCancel: () => void;
  isPending: boolean;
}

export function BookingForm({ onSubmit, onCancel, isPending }: BookingFormProps) {
  const [startAt, setStartAt] = useState<string>('');
  const [endAt, setEndAt] = useState<string>('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(startAt, endAt);
  };

  return (
    <form onSubmit={handleSubmit} className="booking-form">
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
        <button type="submit" className="btn btn-primary" disabled={isPending}>
          {isPending ? 'Booking...' : 'Book'}
        </button>
        <button type="button" className="btn btn-secondary" onClick={onCancel}>
          Cancel
        </button>
      </div>
    </form>
  );
}
