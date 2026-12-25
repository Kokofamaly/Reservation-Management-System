import { useQuery } from '@tanstack/react-query';
import { apiFetch } from '../api/client';
import type { RoomResponseDto } from '../types/room';

function fetchRooms() {
  return apiFetch<RoomResponseDto[]>('/rooms', { method: 'GET' });
}

export function useRooms() {
  return useQuery({
    queryKey: ['rooms'],
    queryFn: fetchRooms,
  });
}
