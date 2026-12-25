import { useNavigate } from 'react-router';
import { RoomCard } from '../components/RoomCard';
import { useRooms } from '../hooks/useRooms';
import './RoomsPage.css';

export function RoomsPage() {
  const navigate = useNavigate();
  const { data: rooms, isLoading, error } = useRooms();

  if (isLoading) return <div>Loading rooms...</div>;
  if (error) return <div>Error loading rooms</div>;

  return (
    <div className="rooms-page">
      <h1>Rooms</h1>
      <ul className="room-list-items">
        {rooms?.map((room) => (
          <RoomCard
            key={room.id}
            room={room}
            onClick={(id) => navigate(`/rooms/${id}`)}
          />
        ))}
      </ul>
    </div>
  );
}
