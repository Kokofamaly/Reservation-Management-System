import type { BookingStatus } from './enums';

export interface BookingResponseDto {
  id: string;
  roomId: number;
  status: BookingStatus;
  startAt: string;
  endAt: string;
  createdAt: string;
  confirmationDeadline: string;
}

export interface CreateBookingDto {
  roomId: number;
  startAt: string;
  endAt: string;
}
