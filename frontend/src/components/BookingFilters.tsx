interface BookingFiltersProps {
  searchTerm: string;
  setSearchTerm: (v: string) => void;
  dateFrom: string;
  setDateFrom: (v: string) => void;
  dateTo: string;
  setDateTo: (v: string) => void;
  onClear: () => void;
}

export function BookingFilters({
  searchTerm,
  setSearchTerm,
  dateFrom,
  setDateFrom,
  dateTo,
  setDateTo,
  onClear,
}: BookingFiltersProps) {
  return (
    <div className="filters">
      <div className="filter-group">
        <label className="filter-label">Search by room</label>
        <input
          className="filter-input"
          type="text"
          placeholder="Room ID..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
        />
      </div>
      <div className="filter-group">
        <label className="filter-label">From</label>
        <input
          className="filter-input"
          type="datetime-local"
          value={dateFrom}
          onChange={(e) => setDateFrom(e.target.value)}
        />
      </div>
      <div className="filter-group">
        <label className="filter-label">To</label>
        <input
          className="filter-input"
          type="datetime-local"
          value={dateTo}
          onChange={(e) => setDateTo(e.target.value)}
        />
      </div>
      <button className="btn btn-secondary" onClick={onClear}>
        Clear
      </button>
    </div>
  );
}
