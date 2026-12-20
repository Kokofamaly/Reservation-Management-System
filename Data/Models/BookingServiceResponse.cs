using Data.Models.Enums;

namespace Data.Models;

public class BookingServiceResponse
{
    public Booking? Booking { get; set; }
    public BookingServiceResponseEnum Response { get; set; }
}