import { useNavigate } from 'react-router';
import type { RoomResponseDto } from '../types/room';

interface RoomCardProps {
  room: RoomResponseDto;
  onClick?: (id: number) => void;
}

export function RoomCard({ room, onClick }: RoomCardProps) {
  const navigate = useNavigate();

  const handleClick = () => {
    if (onClick) {
      onClick(room.id);
    } else {
      navigate(`/rooms/${room.id}`);
    }
  };

  return (
    <li className="room-item clickable" onClick={handleClick}>
      <div className="room-info">
        <strong>{room.name}</strong>
        <span className="room-capacity">Capacity: {room.capacity}</span>
        <span className="room-location">Location: {room.location}</span>
        <span className={`room-status ${room.isActive ? 'active' : 'inactive'}`}>
          {room.isActive ? 'Active' : 'Inactive'}
        </span>
      </div>
    </li>
  );
}
