import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useState, useOptimistic } from 'react';
import { useNavigate } from 'react-router';
import { apiFetch } from '../api/client';
import { useToast } from '../components/Toast';
import { isAdmin } from '../lib/auth';
import type { RoomResponseDto } from '../types/room';
import type { CreateRoomDto, UpdateRoomDto } from '../types/room';
import './AdminPage.css';

function fetchRooms() {
  return apiFetch<RoomResponseDto[]>('/rooms', { method: 'GET' });
}

export function AdminPage() {
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const { addToast } = useToast();

  const [createName, setCreateName] = useState('');
  const [createCapacity, setCreateCapacity] = useState('');
  const [createLocation, setCreateLocation] = useState('');
  const [createIsActive, setCreateIsActive] = useState(true);
  const [editRoomId, setEditRoomId] = useState<number | null>(null);
  const [editName, setEditName] = useState('');
  const [editCapacity, setEditCapacity] = useState('');
  const [editLocation, setEditLocation] = useState('');
  const [editIsActive, setEditIsActive] = useState(true);

  const { data: rooms, isLoading, error } = useQuery({
    queryKey: ['rooms'],
    queryFn: fetchRooms,
  });

  const [optimisticRooms, addOptimisticRoom] = useOptimistic(
    rooms ?? [],
    (current, update: RoomResponseDto) =>
      update.id === -1 ? [...current, update] : current.map((r) => (r.id === update.id ? update : r))
  );

  const createMutation = useMutation({
    mutationFn: (dto: CreateRoomDto) =>
      apiFetch<RoomResponseDto>('/rooms', {
        method: 'POST',
        body: JSON.stringify(dto),
      }),
    onMutate: (dto) => {
      const tempId = -1;
      addOptimisticRoom({
        id: tempId,
        name: dto.name,
        capacity: dto.capacity,
        location: dto.location,
        isActive: dto.isActive,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rooms'] });
      setCreateName('');
      setCreateCapacity('');
      setCreateLocation('');
      setCreateIsActive(true);
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to create room';
      addToast(message);
    },
  });

  const updateMutation = useMutation({
    mutationFn: (dto: UpdateRoomDto) =>
      apiFetch<RoomResponseDto>(`/rooms/${dto.id}`, {
        method: 'PUT',
        body: JSON.stringify(dto),
      }),
    onMutate: (dto) => {
      addOptimisticRoom({
        id: dto.id,
        name: dto.name,
        capacity: dto.capacity,
        location: dto.location,
        isActive: dto.isActive,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rooms'] });
      setEditRoomId(null);
      setEditName('');
      setEditCapacity('');
      setEditLocation('');
      setEditIsActive(true);
    },
    onError: (err) => {
      const message = err instanceof Error ? err.message : 'Failed to update room';
      addToast(message);
    },
  });

  if (!isAdmin()) {
    navigate('/rooms', { replace: true });
    return null;
  }

  if (isLoading) return <div>Loading rooms...</div>;
  if (error) return <div>Error loading rooms</div>;

  const handleCreateSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!createName || !createCapacity || !createLocation) return;
    createMutation.mutate({
      name: createName,
      capacity: parseInt(createCapacity, 10),
      location: createLocation,
      isActive: createIsActive,
    });
  };

  const handleUpdateSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (editRoomId === null || !editName || !editCapacity || !editLocation) return;
    updateMutation.mutate({
      id: editRoomId,
      name: editName,
      capacity: parseInt(editCapacity, 10),
      location: editLocation,
      isActive: editIsActive,
    });
  };

  const startEdit = (room: RoomResponseDto) => {
    setEditRoomId(room.id);
    setEditName(room.name);
    setEditCapacity(String(room.capacity));
    setEditLocation(room.location);
    setEditIsActive(room.isActive);
  };

  return (
    <div className="admin-page">
      <h1>Admin - Rooms</h1>

      <div className="admin-card">
        <h2>Create Room</h2>
        <form onSubmit={handleCreateSubmit} className="admin-form">
          <div className="form-group">
            <label className="form-label">Name</label>
            <input
              type="text"
              className="form-input"
              placeholder="Room name"
              value={createName}
              onChange={(e) => setCreateName(e.target.value)}
              required
            />
          </div>
          <div className="form-group">
            <label className="form-label">Capacity</label>
            <input
              type="number"
              className="form-input"
              placeholder="Capacity"
              value={createCapacity}
              onChange={(e) => setCreateCapacity(e.target.value)}
              required
            />
          </div>
          <div className="form-group">
            <label className="form-label">Location</label>
            <input
              type="text"
              className="form-input"
              placeholder="Location"
              value={createLocation}
              onChange={(e) => setCreateLocation(e.target.value)}
              required
            />
          </div>
          <div className="form-group">
            <label className="form-label">Active</label>
            <select
              className="form-input"
              value={createIsActive ? 'true' : 'false'}
              onChange={(e) => setCreateIsActive(e.target.value === 'true')}
            >
              <option value="true">Yes</option>
              <option value="false">No</option>
            </select>
          </div>
          <button type="submit" className="btn btn-primary" disabled={createMutation.isPending}>
            {createMutation.isPending ? 'Creating...' : 'Create Room'}
          </button>
        </form>
      </div>

      <div className="admin-card">
        <h2>Rooms</h2>
        <ul className="admin-room-list">
          {optimisticRooms.map((room) => (
            <li key={room.id} className="admin-room-item">
              <div className="admin-room-info">
                <strong>{room.name}</strong>
                <span className="admin-room-detail">Capacity: {room.capacity}</span>
                <span className="admin-room-detail">Location: {room.location}</span>
                <span className={`admin-room-status ${room.isActive ? 'active' : 'inactive'}`}>
                  {room.isActive ? 'Active' : 'Inactive'}
                </span>
              </div>
              <div className="admin-room-actions">
                <button
                  className="btn btn-sm btn-outline"
                  onClick={() => startEdit(room)}
                >
                  Edit
                </button>
              </div>
            </li>
          ))}
        </ul>
      </div>

      {editRoomId !== null && (
        <div className="admin-card">
          <h2>Edit Room</h2>
          <form onSubmit={handleUpdateSubmit} className="admin-form">
            <div className="form-group">
              <label className="form-label">Name</label>
              <input
                type="text"
                className="form-input"
                placeholder="Room name"
                value={editName}
                onChange={(e) => setEditName(e.target.value)}
                required
              />
            </div>
            <div className="form-group">
              <label className="form-label">Capacity</label>
              <input
                type="number"
                className="form-input"
                placeholder="Capacity"
                value={editCapacity}
                onChange={(e) => setEditCapacity(e.target.value)}
                required
              />
            </div>
            <div className="form-group">
              <label className="form-label">Location</label>
              <input
                type="text"
                className="form-input"
                placeholder="Location"
                value={editLocation}
                onChange={(e) => setEditLocation(e.target.value)}
                required
              />
            </div>
            <div className="form-group">
              <label className="form-label">Active</label>
              <select
                className="form-input"
                value={editIsActive ? 'true' : 'false'}
                onChange={(e) => setEditIsActive(e.target.value === 'true')}
              >
                <option value="true">Yes</option>
                <option value="false">No</option>
              </select>
            </div>
            <div className="form-actions">
              <button type="submit" className="btn btn-primary" disabled={updateMutation.isPending}>
                {updateMutation.isPending ? 'Updating...' : 'Update Room'}
              </button>
              <button
                type="button"
                className="btn btn-secondary"
                onClick={() => setEditRoomId(null)}
              >
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
}
