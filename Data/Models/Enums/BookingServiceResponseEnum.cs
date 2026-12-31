namespace Data.Models.Enums;

public enum BookingServiceResponseEnum
{
    Created,
    Updated,
    FailedToUpdate,
    InvalidTimeframe,
    RoomNotFound,
    RoomIsInactive,
    RoomUnavailable,
    OverBookingLimit
}