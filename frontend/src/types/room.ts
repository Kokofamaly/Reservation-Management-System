export interface RoomResponseDto {
  id: number;
  name: string;
  capacity: number;
  location: string;
  isActive: boolean;
}

export interface CreateRoomDto {
  name: string;
  capacity: number;
  location: string;
  isActive: boolean;
}

export interface UpdateRoomDto {
  id: number;
  name: string;
  capacity: number;
  location: string;
  isActive: boolean;
}
